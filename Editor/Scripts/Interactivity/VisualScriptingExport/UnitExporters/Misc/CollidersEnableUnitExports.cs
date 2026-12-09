using System;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityGLTF.Interactivity.Export;
using UnityGLTF.Interactivity.Schema;

namespace UnityGLTF.Interactivity.VisualScripting.Export
{
    
    public class CollidersGetEnableUnitExport : IUnitExporter
    {
        public Type unitType { get => typeof(GetMember); }

        [InitializeOnLoadMethod]
        private static void Register()
        {
            GetMemberUnitExport.RegisterMemberExporter(typeof(Collider), nameof(Collider.enabled), new CollidersGetEnableUnitExport());
        }
        
        public bool InitializeInteractivityNodes(UnitExporter unitExporter)
        {
            var unit = unitExporter.unit as GetMember;
                
            var selectableNode = unitExporter.CreateNode<Pointer_GetNode>();

            SelectableExtensionHelper.AddExtension(unitExporter, unit, selectableNode);
            
            PointersHelperVS.SetupPointerTemplateAndTargetInput(selectableNode,
                PointersHelper.IdPointerNodeRef,
                unit.target, SelectableExtensionHelper.PointerTemplateRef,
                GltfTypes.Bool);
            selectableNode.ValueOut(Pointer_GetNode.IdValue).MapToPort(unit.value);
            return true;
        }
    }
    
    public class CollidersSetEnableUnitExport : IUnitExporter
    {
        public Type unitType { get => typeof(SetMember); }

        [InitializeOnLoadMethod]
        private static void Register()
        {
            SetMemberUnitExport.RegisterMemberExporter(typeof(Collider), nameof(Collider.enabled), new CollidersSetEnableUnitExport());
        }
        
        public bool InitializeInteractivityNodes(UnitExporter unitExporter)
        {
            var unit = unitExporter.unit as SetMember;
            var selectableNode = unitExporter.CreateNode<Pointer_SetNode>();
            // a disabled collider gets neither clicks nor pointer enter/exit in Unity
            var hoverableNode = unitExporter.CreateNode<Pointer_SetNode>();
            
            SelectableExtensionHelper.AddExtension(unitExporter, unit, selectableNode);
            HoverableExtensionHelper.AddExtension(unitExporter, unit, hoverableNode);

            selectableNode.FlowIn(Pointer_SetNode.IdFlowIn).MapToControlInput(unit.assign);
            PointersHelperVS.SetupPointerTemplateAndTargetInput(selectableNode,
                PointersHelper.IdPointerNodeRef,
                unit.target, SelectableExtensionHelper.PointerTemplateRef,
                GltfTypes.Bool);
            selectableNode.ValueIn(Pointer_SetNode.IdValue).MapToInputPort(unit.input);

            selectableNode.FlowOut(Pointer_SetNode.IdFlowOut)
                .ConnectToFlowDestination(hoverableNode.FlowIn(Pointer_SetNode.IdFlowIn));
            PointersHelperVS.SetupPointerTemplateAndTargetInput(hoverableNode,
                PointersHelper.IdPointerNodeRef,
                unit.target, HoverableExtensionHelper.PointerTemplateRef,
                GltfTypes.Bool);
            hoverableNode.ValueIn(Pointer_SetNode.IdValue).MapToInputPort(unit.input);
            
            hoverableNode.FlowOut(Pointer_SetNode.IdFlowOut).MapToControlOutput(unit.assigned);
            return true;
        }
    }
}