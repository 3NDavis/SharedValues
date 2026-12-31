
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
   
   
   
using SharedValues.Core.Curves;
using System;
using UnityEngine;

//To see a visual representation of the values go here:
//https://www.desmos.com/calculator/qhvwgqb3bf

namespace SharedValues.Upgradable
{
    [CreateAssetMenu(menuName = "Shared Values/Upgradable/Value Modifer/Float", fileName = "SharedValMod_Float_Name")]
    public class ValueModifierFloat : SharedUpgradableSOBase
    {
#region  Variables
        public static implicit operator string( ValueModifierFloat modifier )
		{
			return modifier.name;
		}
        
        [Header("Domain")]
        [Min(0)]
        [SerializeField] private float minDomain = 0;
        public float MinDomain => minDomain;
        [SerializeField] private float maxDomain = 2;
        public float MaxDomain => maxDomain;

        /// <summary>
        /// The ammount that will be stepped up/down if Step is Called
        /// </summary>
        [Tooltip("The ammount that will be stepped up/down if Step is Called")]
        [SerializeField] private float stepValue = 0.1f;
        public float StepValue => stepValue; 

        public float GetSteppedUp(float currentDomain) => GetStepped(currentDomain);
        public float GetSteppedDown(float currentDomain) => GetStepped(currentDomain, true);
        private float GetStepped(float currentDomain, bool stepDown = false)
        {
            var step = stepDown ? -stepValue : stepValue;
            float domain = currentDomain + stepValue;
            domain = ClampDomain(domain);

            return domain;
        }

        public float ClampDomain(float domain)
        {
            if(MaxDomain > 0)
                domain = Mathf.Clamp(domain, MinDomain, MaxDomain);
            else
                domain = Mathf.Max(domain, MinDomain);
            return domain;
        }

        /// <summary> The default value of the modification, for bools 0 is false, 1 is true </summary>
        [SerializeField] private float defaultDomainValue = 1;
        public float DefaultValue => defaultDomainValue;

        [Header("DomainToMod")]
        [SerializeField] private float domainToModModification = 1;
        [SerializeField] private ModificationType domainToModModificationType = ModificationType.multiply;
        [SerializeField] private float domainToModSCurveSlope = 10;
        [SerializeField] private AnimationCurve domainToModCustomCurve;


        [Header("ModToOutput")]
        [SerializeField] private ModificationType modificationType = ModificationType.add;
        [SerializeField] private float sCurveSlope = 10;
        [SerializeField] private AnimationCurve curve;

        [NonSerialized] private float lastDomainUsed;
        [NonSerialized] private float lastValueIn;
        [NonSerialized] private float lastValueOut;

#region DebugVariables
        #if UNITY_EDITOR
        [Header("Runtime Debug")]
        [SerializeField] private float lastDomain;
        [SerializeField] private float lastValue;
        [SerializeField] private float lastOut;

        [Header("Editor Debug")]
        [SerializeField] private float debugBaseValue;
        [SerializeField] private float debugDomainValue;
        [SerializeField] private float debugMod;
        [SerializeField] private float debugOut;
        #endif
#endregion
#endregion


        private bool CheckForDifferentInputs(float newValueIn, float newDomain)
        {
            if(newDomain == lastDomainUsed & newValueIn == lastValueIn)
                return true;

            return false;
        }

//To see a visual representation of the values go here:
//https://www.desmos.com/calculator/qhvwgqb3bf

/// <param name="baseValue"></param>
/// <returns>A Modified float based on the modification Type</returns>
        public virtual float GetModifiedFloat(float baseValue, float domain)
        {
            if (CheckForDifferentInputs(baseValue, domain))
            {
                return lastValueOut;
            }

            var mod = ConvertValueWithModification(domain, domainToModModification, domainToModModificationType, domainToModSCurveSlope, domainToModCustomCurve);

            lastValueOut = ConvertValueWithModification(baseValue, mod, modificationType, sCurveSlope, curve);
            lastValueIn = baseValue;
            lastDomainUsed = domain;

            #if UNITY_EDITOR
            lastOut = lastValueOut;
            lastValue = lastValueIn;
            lastDomain = lastDomainUsed;
            #endif

            return lastValueOut;
        }
        private float ConvertValueWithModification(float value, float modificationValue, ModificationType modificationType, float sCurve, AnimationCurve curve)
        {
            switch (modificationType)
            {
                case ModificationType.add:
                    return value + modificationValue;
                case ModificationType.subtract:
                    return value - modificationValue;

                case ModificationType.multiply:
                    return value * modificationValue;
                case ModificationType.divide:
                    return value / modificationValue;

                case ModificationType.raiseValueToMod:
                    return Mathf.Pow(value, modificationValue);

                case ModificationType.raiseModToValue:
                    return Mathf.Pow(modificationValue, value);

                case ModificationType.logBaseModToValue:
                    if(modificationValue == 1| value == 1)
                        return 0;
                    if(modificationValue <= 0 | value <= 0)
                        return 0;
                    return Mathf.Log(value, modificationValue);

                case ModificationType.logBaseValueToMod:
                    if(modificationValue == 1| value == 1)
                        return 0;
                    if(modificationValue <= 0 | value <= 0)
                        return 0;
                    return Mathf.Log(modificationValue, value);

                case ModificationType.replace:
                    return modificationValue;

                case ModificationType.sCurve:
                    return SCurve.Evaluate(minDomain, maxDomain, value, modificationValue, sCurve);

                case ModificationType.zCurve:
                    return SCurve.Evaluate(minDomain, maxDomain, value, modificationValue, sCurve, true);

                case ModificationType.customCurve:
                    return curve.Evaluate(value);

                default:
                    return modificationValue;
            }
        }



        /// <param name="value"></param>
        /// <returns>A modified integer based on the modification type</returns>
        public int GetModifiedInt(int value, float modificationValue)
        {
            float fValue = value;
            fValue = GetModifiedFloat(fValue, modificationValue);
            return (int)fValue;
        }

        /// <summary>
        /// Determines how the modification applies to the target value
        /// </summary>
        /// 
//To see a visual representation of the modifications go here:
//https://www.desmos.com/calculator/qhvwgqb3bf
        private enum ModificationType
        {
            /// <summary>
            /// Adds the modification value to the target value
            /// </summary>
            add,
            subtract,
            /// <summary>
            /// Multiplies the modification value to the target value
            /// </summary>
            multiply,
            divide,
            /// <summary>
            /// Raises the target value to the power of the modification value
            /// </summary>
            raiseValueToMod,
            /// <summary>
            /// Raises the modification value to the power of the target value
            /// </summary>
            raiseModToValue,
            /// <summary>
            /// Performs a logarithm using the modification's value as the base to the target value
            /// </summary>
            logBaseModToValue,
            /// <summary>
            /// Performs a logarithm using the target's value as the base to the modification value
            /// </summary>
            logBaseValueToMod,
            /// <summary>
            /// Performs a calculation starting exponential which turns logarithmic at the target value 
            /// </summary>
            sCurve,
            /// <summary>
            /// Performs a calculation starting logarithmic which turns exponential at the target value 
            /// </summary>
            zCurve,
            /// <summary>
            /// Replaces the target with the curve value a x = modification value
            /// </summary>
            customCurve,
            /// <summary>
            /// Replaces the target value with the modification's value
            /// </summary>
            replace,
        }


#if UNITY_EDITOR
        void OnValidate()
        {
            if(maxDomain > 0)
            {
                maxDomain = Mathf.Max(maxDomain, minDomain);
                defaultDomainValue = Mathf.Clamp(defaultDomainValue, minDomain, maxDomain);
            }
            else
            {
                defaultDomainValue = Mathf.Max(defaultDomainValue, minDomain);
            }

            debugMod = ConvertValueWithModification(debugDomainValue, domainToModModification, domainToModModificationType, domainToModSCurveSlope, domainToModCustomCurve);
            debugOut = ConvertValueWithModification(debugBaseValue, debugMod, modificationType, sCurveSlope, curve);
        }
#endif
    }
}
