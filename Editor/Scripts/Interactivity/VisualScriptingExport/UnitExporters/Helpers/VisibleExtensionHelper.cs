using GLTF.Schema;
using Unity.VisualScripting;
using UnityEngine;
using UnityGLTF.Interactivity.Export;
using UnityGLTF.Interactivity.Schema;

namespace UnityGLTF.Interactivity.VisualScripting.Export
{
    public static class VisibleExtensionHelper
    {
        public static string PointerTemplateByIndex => PointersHelper.IdPointerVisibilityByIndex;
        public static string PointerTemplateRef => PointersHelper.IdPointerVisibilityRef;
                                                         
        public static void AddExtension(UnitExporter unitExporter, IUnit unit, GltfInteractivityExportNode node)
        {
            if (ValueInputHelper.TryGetValueInput(unit.valueInputs, "value", out var valueInput))
                node.ValueIn(Pointer_SetNode.IdValue).MapToInputPort(valueInput);

            // Add Extension to the node the unit targets (not to the value input)
            var nodeIndex = TargetNodeHelper.GetTargetNodeIndex(unitExporter, unit, out var isStatic);
            if (isStatic)
                unitExporter.vsExportContext.AddVisibilityExtensionToNode(nodeIndex);
            else
                unitExporter.vsExportContext.AddVisibilityExtensionToAllNodes();
        }
    }
}
