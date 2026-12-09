using Unity.VisualScripting;
using UnityEngine;

namespace UnityGLTF.Interactivity.VisualScripting.Export
{
    internal static class TargetNodeHelper
    {
        /// <summary>
        /// Resolves the glTF node index of the GameObject/Component a member unit targets.
        /// isStatic is false when the target is only known at runtime (e.g. comes from a variable or another unit).
        /// </summary>
        public static int GetTargetNodeIndex(UnitExporter unitExporter, IUnit unit, out bool isStatic)
        {
            isStatic = false;
            if (!ValueInputHelper.TryGetValueInput(unit.valueInputs, "target", out var targetInput))
                return -1;

            if (!unitExporter.IsInputLiteralOrDefaultValue(targetInput, out var target))
                return -1;

            Transform transform = null;
            if (target is GameObject go && go)
                transform = go.transform;
            else if (target is Component component && component)
                transform = component.transform;

            if (!transform)
                return -1;

            isStatic = true;
            return unitExporter.vsExportContext.exporter.GetTransformIndex(transform);
        }
    }
}
