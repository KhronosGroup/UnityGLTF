using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using UnityGLTF.Interactivity.Schema;

namespace UnityGLTF.Interactivity.Export
{
    /// <summary>
    /// Merges identical pure nodes (common subexpression elimination).
    /// Nodes without flow sockets are evaluated each time one of their outputs is read, so two of them with the same
    /// operation, configuration and inputs always give the same values and can share one node. This covers
    /// math/*, type/* and the configured getters (variable/get, pointer/get), and runs to a fixpoint, so chains of
    /// duplicates (e.g. pointer/get -> extract3 -> mul) collapse completely.
    /// Not merged: nodes with flow sockets (state, side effects) and math/random (every node is its own random stream).
    /// </summary>
    public class DeduplicationCleanUp : ICleanUp
    {
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#else
        [UnityEngine.RuntimeInitializeOnLoadMethod]
#endif
        private static void Register()
        {
          CleanUpRegistry.RegisterCleanUp(new DeduplicationCleanUp());
        }

        private static bool IsMergeable(GltfInteractivityExportNode node)
        {
            var schema = node.Schema;
            if (schema == null || schema.InputFlowSockets.Count > 0 || schema.OutputFlowSockets.Count > 0)
                return false;
            if (node.FlowConnections.Count > 0)
                return false;
            return schema.Op != "math/random";
        }

        // a node kept in one pass can be merged in a later one: follow the chain to the node that stays
        private static int Resolve(Dictionary<int, int> canonical, int index)
        {
            while (canonical.TryGetValue(index, out var next))
                index = next;
            return index;
        }

        // What a literal is written as. Before serialization some literals are still Unity objects (e.g. a Material
        // that is resolved to an index later), those compare by identity.
        private static int uniqueCounter;

        private static string Literal(object value, System.Func<Newtonsoft.Json.Linq.JObject> serialize)
        {
            if (value is UnityEngine.Object unityObject)
                return "obj#" + unityObject.GetInstanceID();
            try
            {
                var json = serialize();
                return json == null ? "null" : json.ToString(Formatting.None);
            }
            catch (System.Exception)
            {
                // unknown literal: never merge (hash codes are not unique)
                return value == null ? "null" : "unique#" + (++uniqueCounter);
            }
        }

        private static string Key(GltfInteractivityExportNode node, Dictionary<int, int> canonical)
        {
            var sb = new StringBuilder(node.Schema.Op);
            sb.Append('|').Append(node.Schema.GetType().FullName);
            foreach (var config in node.Configuration.OrderBy(c => c.Key, System.StringComparer.Ordinal))
            {
                sb.Append("|c:").Append(config.Key).Append('=');
                sb.Append(config.Value == null ? "null" : Literal(config.Value.Value, () => config.Value.SerializeObject()));
            }
            foreach (var input in node.ValueInConnection.OrderBy(v => v.Key, System.StringComparer.Ordinal))
            {
                var socket = input.Value;
                sb.Append("|v:").Append(input.Key).Append('=');
                if (socket.Node != null && socket.Node.Value != -1)
                {
                    var source = Resolve(canonical, socket.Node.Value);
                    sb.Append('n').Append(source).Append('.').Append(socket.Socket);
                }
                else
                {
                    // literal: compare what gets written (value and type), plus the C# type and restrictions,
                    // which still drive type resolution before the types are final
                    sb.Append("t").Append(socket.Type).Append(':').Append(socket.Value?.GetType().FullName ?? "null")
                        .Append(':').Append(Literal(socket.Value, socket.SerializeObject));
                }
                var restriction = socket.typeRestriction;
                if (restriction != null)
                    sb.Append("|r:").Append(restriction.fromInputPort).Append(',').Append(restriction.limitToType);
            }
            foreach (var output in node.OutputValueSocket.OrderBy(o => o.Key, System.StringComparer.Ordinal))
            {
                var expected = output.Value?.expectedType;
                sb.Append("|o:").Append(output.Key).Append('=')
                    .Append(expected?.fromInputPort).Append(',').Append(expected?.typeIndex);
            }
            return sb.ToString();
        }

        public void OnCleanUp(CleanUpTask task)
        {
            var nodes = task.context.Nodes;
            var candidates = nodes.Where(IsMergeable).ToList();
            if (candidates.Count < 2)
                return;

            // merged node index -> index of the node it is replaced by (all indices are stable until removal)
            var canonical = new Dictionary<int, int>();
            bool changed;
            do
            {
                changed = false;
                var table = new Dictionary<string, int>();
                foreach (var node in candidates)
                {
                    if (canonical.ContainsKey(node.Index))
                        continue;
                    var key = Key(node, canonical);
                    if (table.TryGetValue(key, out var first))
                    {
                        canonical[node.Index] = first;
                        changed = true;
                    }
                    else
                        table.Add(key, node.Index);
                }
            } while (changed);

            if (canonical.Count == 0)
                return;

            // rewire every value input that reads a merged node (outputs keep their socket names: same schema)
            foreach (var node in nodes)
            {
                foreach (var socket in node.ValueInConnection.Values)
                {
                    if (socket.Node != null && canonical.ContainsKey(socket.Node.Value))
                        socket.Node = Resolve(canonical, socket.Node.Value);
                }
            }

            // RemoveNode moves the last node into the freed slot (changing indices), so collect the nodes first
            var toRemove = candidates.Where(n => canonical.ContainsKey(n.Index)).ToList();
            foreach (var node in toRemove)
                task.RemoveNode(node);
        }
    }
}
