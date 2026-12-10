using UnityGLTF.Interactivity.Schema;

namespace UnityGLTF.Interactivity.Export
{
    public class VariablesHelpers
    {
        private static void CheckVariableId(INodeExporter exporter, int id)
        {
            if (id < 0 || id >= exporter.Context.variables.Count)
                throw new System.ArgumentOutOfRangeException(nameof(id), id,
                    "Invalid variable index. The variable was not registered, e.g. because its type is missing or not supported.");
        }
        
        public static GltfInteractivityExportNode GetVariable(INodeExporter exporter, int id, out ValueOutRef value)
        {
            CheckVariableId(exporter, id);
            var node = exporter.CreateNode<Variable_GetNode>();
            
            var varType = exporter.Context.variables[id].Type;
            node.OutputValueSocket[Variable_GetNode.IdOutputValue].expectedType = ExpectedType.GtlfType(varType);
            node.Configuration["variable"].Value = id;
            
            value = node.FirstValueOut();
            return node;
        }
        
        public static GltfInteractivityExportNode SetVariable(INodeExporter exporter, int id)
        {
            CheckVariableId(exporter, id);
            var node = exporter.CreateNode<Variable_SetNode>();
            node.Configuration[Variable_SetNode.IdConfigVarIndices].Value = new int[] {id};
            node.ValueIn(id.ToString()).SetType(TypeRestriction.LimitToType(exporter.Context.variables[id].Type));
            return node;
        }

        public static GltfInteractivityExportNode SetVariableStaticValue(INodeExporter exporter, int id, object value, out FlowInRef flowIn, out FlowOutRef flowOut)
        {
            CheckVariableId(exporter, id);
            var node = exporter.CreateNode<Variable_SetNode>();
            
            var variableType = exporter.Context.variables[id].Type;
            flowIn = node.FlowIn(Variable_SetNode.IdFlowIn);
            flowOut = node.FlowOut(Variable_SetNode.IdFlowOut);

            node.Configuration[Variable_SetNode.IdConfigVarIndices].Value = new int[] {id};

            node.ValueIn(id.ToString()).SetValue(value).SetType(TypeRestriction.LimitToType(variableType));
            return node;
        }

        public static GltfInteractivityExportNode SetVariable(INodeExporter exporter, int id, ValueOutRef valueSource,
            FlowOutRef fromFlow, FlowInRef targetFlowIn = null)
        {
            var node = SetVariable(exporter, id, out var value, out var flowIn, out var flowOut);
            value.ConnectToSource(valueSource); 
            fromFlow.ConnectToFlowDestination(flowIn);
            if (targetFlowIn != null) 
                flowOut.ConnectToFlowDestination(targetFlowIn);
            
            return node;
        }
        
        public static GltfInteractivityExportNode SetVariable(INodeExporter exporter, int id, out ValueInRef value, out FlowInRef flowIn, out FlowOutRef flowOut)
        {
            CheckVariableId(exporter, id);
            var node = exporter.CreateNode<Variable_SetNode>();
            
            var variableType = exporter.Context.variables[id].Type;
            flowIn = node.FlowIn(Variable_SetNode.IdFlowIn);
            flowOut = node.FlowOut(Variable_SetNode.IdFlowOut);
            
            value = node.ValueIn(id.ToString()).SetType(TypeRestriction.LimitToType(variableType));
            
            node.Configuration[Variable_SetNode.IdConfigVarIndices].Value = new int[] {id};
            
            return node;
        }
        
    }
}