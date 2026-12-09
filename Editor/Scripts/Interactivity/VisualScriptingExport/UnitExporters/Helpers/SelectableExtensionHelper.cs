using GLTF.Schema;
using Unity.VisualScripting;
using UnityEngine;
using UnityGLTF.Interactivity.Export;
using UnityGLTF.Interactivity.Schema;

namespace UnityGLTF.Interactivity.VisualScripting.Export
{
    public static class SelectableExtensionHelper
    {
        public static string PointerTemplateByIndex => PointersHelper.IdPointerSelectabilityByIndex;
        public static string PointerTemplateRef => PointersHelper.IdPointerSelectabilityRef;
        
        public static void AddExtension(UnitExporter unitExporter, IUnit unit, GltfInteractivityExportNode node)
        {
            if (ValueInputHelper.TryGetValueInput(unit.valueInputs, "value", out var valueInput))
                node.ValueIn(Pointer_SetNode.IdValue).MapToInputPort(valueInput);

            // Add Extension to the node the unit targets (not to the value input).
            // Initially invisible nodes are set to unselectable later by AddSelectabilityExtensionToInvisibleNodes
            var nodeIndex = TargetNodeHelper.GetTargetNodeIndex(unitExporter, unit, out var isStatic);
            if (isStatic)
                unitExporter.vsExportContext.AddSelectabilityExtensionToNode(nodeIndex);
            else
                unitExporter.vsExportContext.AddSelectabilityExtensionToAllNodes();
        }
    }
}
