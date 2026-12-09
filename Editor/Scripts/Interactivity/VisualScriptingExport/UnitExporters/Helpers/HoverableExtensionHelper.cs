using Unity.VisualScripting;
using UnityGLTF.Interactivity.Export;
using UnityGLTF.Interactivity.Schema;

namespace UnityGLTF.Interactivity.VisualScripting.Export
{
    /// <summary>
    /// Hoverability counterpart of <see cref="SelectableExtensionHelper"/>: inactive GameObjects and disabled colliders
    /// get no pointer enter/exit in Unity, and KHR_node_visibility does not affect hover, so the exporters that write
    /// selectability (SetActive, Collider.enabled) write hoverability too.
    /// </summary>
    public static class HoverableExtensionHelper
    {
        public static string PointerTemplateByIndex => PointersHelper.IdPointerHoverabilityByIndex;
        public static string PointerTemplateRef => PointersHelper.IdPointerHoverabilityRef;

        public static void AddExtension(UnitExporter unitExporter, IUnit unit, GltfInteractivityExportNode node)
        {
            if (ValueInputHelper.TryGetValueInput(unit.valueInputs, "value", out var valueInput))
                node.ValueIn(Pointer_SetNode.IdValue).MapToInputPort(valueInput);

            // Initially invisible nodes are set to unhoverable later by AddSelectabilityExtensionToInvisibleNodes
            var nodeIndex = TargetNodeHelper.GetTargetNodeIndex(unitExporter, unit, out var isStatic);
            if (isStatic)
            {
                if (nodeIndex != -1)
                    unitExporter.vsExportContext.AddHoverabilityExtensionToNode(nodeIndex);
            }
            else
                unitExporter.vsExportContext.AddHoverabilityExtensionToAllNodes();
        }
    }
}
