
   //Copyright 2026 Ethan Davis

   //Licensed under the Apache License, Version 2.0 (the "License");
   //you may not use this file except in compliance with the License.
   //You may obtain a copy of the License at
   //  http://www.apache.org/licenses/LICENSE-2.0

   //Unless required by applicable law or agreed to in writing, software
   //distributed under the License is distributed on an "AS IS" BASIS,
   //WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   //See the License for the specific language governing permissions and
   //limitations under the License.
   
   
   
using System;
using SharedValues.Upgradable;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace SharedValues.Upgradable.Editor
{
    [CustomEditor(typeof(ValueModifierFloat), true)]
    public class ValueModifierDrawer : UnityEditor.Editor
    {
        public VisualTreeAsset propertyUXML;

        EnumField upgradeTypeField;
        SerializedProperty domainToModTypeProp;
        SerializedProperty modToFinalTypeProp;

        EnumField vectorModTypeField;
        VisualElement boolDomainFields;

        FloatField finalsCurveField;
        CurveField finalAnimCurveField;

        FloatField modsCurveField;
        CurveField modAnimCurveField;

    void OnEnable()
    {
        domainToModTypeProp = serializedObject.FindProperty("domainToModModificationType");
        modToFinalTypeProp = serializedObject.FindProperty("modificationType");
    }

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement myProperty = new VisualElement();
            VisualElement uxmlContent = propertyUXML.CloneTree();

            var DomainRoot = uxmlContent.Q<VisualElement>("Domains");
            var DomainToModRoot = uxmlContent.Q<VisualElement>("DomainToMod");
            var ModToFinalRoot = uxmlContent.Q<VisualElement>("ModToFinal");

            modsCurveField = DomainToModRoot.Q<FloatField>("sCurveSlope");
            modAnimCurveField = DomainToModRoot.Q<CurveField>("animCurve");

            var modsUpgradeTypeField = DomainToModRoot.Q<EnumField>("domainToModType");
            modsUpgradeTypeField.RegisterCallback<ChangeEvent<Enum>>(ShowComplexValues);

            finalsCurveField = ModToFinalRoot.Q<FloatField>("sCurveSlope");
            finalAnimCurveField = ModToFinalRoot.Q<CurveField>("animCurve");

            upgradeTypeField = ModToFinalRoot.Q<EnumField>("modificationType");
            upgradeTypeField.RegisterCallback<ChangeEvent<Enum>>(ShowComplexValues);


            vectorModTypeField = ModToFinalRoot.Q<EnumField>("vectorModType");
            vectorModTypeField.style.display = serializedObject.targetObject is ValueModifierVector2 | serializedObject.targetObject is ValueModifierVector3 ? 
                DisplayStyle.Flex : DisplayStyle.None;

            var isBoolHideStyle = serializedObject.targetObject is ValueModifierBool ?
                DisplayStyle.None : DisplayStyle.Flex;
            DomainRoot.style.display = isBoolHideStyle;

            boolDomainFields = uxmlContent.Q<VisualElement>("boolMod");
            boolDomainFields.style.display = serializedObject.targetObject is ValueModifierBool ? 
                DisplayStyle.Flex : DisplayStyle.None;

            ShowComplexValues();

            myProperty.Add(uxmlContent);

            return myProperty;
        }

        private void ShowComplexValues(ChangeEvent<Enum> evt)
        {
            ShowComplexValues();
        }

        private void ShowComplexValues()
        {
            int finalTypeIndex = modToFinalTypeProp.enumValueIndex; 
            finalsCurveField.style.display = finalTypeIndex == 8 || finalTypeIndex == 9 ? DisplayStyle.Flex : DisplayStyle.None;
            finalAnimCurveField.style.display = finalTypeIndex == 10 ? DisplayStyle.Flex : DisplayStyle.None;

            int modTypeIndex = domainToModTypeProp.enumValueIndex;
            modsCurveField.style.display = modTypeIndex == 8 || modTypeIndex == 9 ? DisplayStyle.Flex : DisplayStyle.None;
            modAnimCurveField.style.display = modTypeIndex == 10 ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}

