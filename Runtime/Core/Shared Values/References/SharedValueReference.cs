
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
using UnityEngine;

namespace SharedValues.Core
{
    public abstract class SharedValueReference : ISetInstancer
    {
        protected enum ReferenceType
        {
            value,
            global,
            instanced,
            mono,
        }

        [SerializeField] private ReferenceType referenceType;
        protected ReferenceType _ReferenceType => referenceType;

        [SerializeField] private ScriptableObjectInstancer instanceGroup;
        protected ScriptableObjectInstancer InstanceGroup => instanceGroup;
        public void SetInstancer(ScriptableObjectInstancer instancer){instanceGroup = instancer;}
    }

    public class SharedValueReference<T> : SharedValueReference, IValueSpecialSetter<T>,  IValueEventHandler<T>
    {
        [SerializeField] private T variableValue;
        private T VariableValue { get { return variableValue; } set { this.variableValue = value; onValueChanged?.Invoke(this.variableValue); } }
        public event Action<T> onValueChanged;
        
        [SerializeField] private SharedValue<T> sharedValue;
        protected internal SharedValue<T> SharedValue => sharedValue;

        [SerializeField] private MonoValue<T> monoValue;
        protected internal MonoValue<T> MonoValue => monoValue;

        /// <summary>
        /// Allows the shared value to be used in the place of a value.
        /// Ex sharedIntReference += 1 instead of sharedIntReference.Value += 1
        /// </summary>
        /// <param name="reference"></param>
		public static implicit operator T( SharedValueReference<T> reference )
		{
			return reference.Value;
		}

#if UNITY_EDITOR
        [Tooltip("<b>Playmode Only!</b> The value that the shared value reference is using, only updates when accessed.")]
        [SerializeField] private T actualValue;
#endif


        public void SetValueWithoutNotify(T value)
        {
            switch (_ReferenceType)
            {
                case ReferenceType.value:
                    this.VariableValue = value;
                    break;
                case ReferenceType.global:
                    sharedValue.SetValueWithoutNotify(value);
                    break;
                case ReferenceType.instanced:
                    SharedValue<T> castSharedVal = (SharedValue<T>)InstanceGroup.GetInstance(sharedValue);
                    castSharedVal.SetValueWithoutNotify(value);
                    break;
                case ReferenceType.mono:
                    monoValue.SetValueWithoutNotify(value);
                    break;

                default:
                    this.VariableValue = value;
                    break;
            }
            SetActualValue(value);
        }

        private void SetActualValue(T Value)
        {
#if UNITY_EDITOR
            actualValue = Value;
#endif
        }

        /// <summary>
        /// Will set the value and broadcast a change if the value is different to the current one
        /// </summary>
        /// <param name="value"></param>
        public void SetValueWithBroadcastIfChange(T value)
        {
            if(Value.Equals(value))
                return;
            
            Value = value;
        }

        public T Value
        {
            get
            {
                switch (_ReferenceType)
                {
                    case ReferenceType.value:
                        SetActualValue(VariableValue);
                        return VariableValue;
                    case ReferenceType.global:
                        SetActualValue(sharedValue.Value);
                        return sharedValue.Value;
                    case ReferenceType.instanced:
#if UNITY_EDITOR
                        if (Application.isPlaying)
                        {
#endif
                            SharedValue<T> castSharedVal = InstanceGroup.GetInstance(sharedValue);
                            SetActualValue(castSharedVal.Value);
                            return castSharedVal.Value;
#if UNITY_EDITOR
                        }
                        SetActualValue(sharedValue.Value);
                        return sharedValue.Value;
#endif
                    case ReferenceType.mono:
                        SetActualValue(monoValue.Value);
                        return monoValue.Value;
                    default:
                        SetActualValue(VariableValue);
                        return VariableValue;
                }
            }
            set
            {
#if UNITY_EDITOR
                actualValue = value;
#endif
                switch (_ReferenceType)
                {
                    case ReferenceType.value:
                        VariableValue = value;
                        break;
                    case ReferenceType.global:
                        sharedValue.Value = value;
                        break;
                    case ReferenceType.instanced:
                        SharedValue<T> castSharedVal = (SharedValue<T>)InstanceGroup.GetInstance(sharedValue);
                        castSharedVal.Value = value;
                        break;
                    case ReferenceType.mono:
                        monoValue.Value = value;
                        break;

                    default:
                        VariableValue = value;
                        break;
                }
                SetActualValue(value);
            }
        }

        public void AddListener(Action<T> action)
        {
            switch (_ReferenceType)
            {
                case ReferenceType.value:
                    onValueChanged += action;
                    break;
                case ReferenceType.global:
                    sharedValue.onValueChanged += action;
                    break;
                case ReferenceType.instanced:
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    //if(InstanceGroup.sharedValueInstances == null)
                    //  Debug.Log($"The {InstanceGroup.gameObject.name} does not have a shared value instance, this is likely because you are trying to subscribe in OnEnable.");
#endif
                    SharedValue<T> castSharedVal = (SharedValue<T>)InstanceGroup.GetInstance(sharedValue);
                    castSharedVal.onValueChanged += action;
                    break;
                case ReferenceType.mono:
                    monoValue.AddListener(action);
                    break;

                default:
                    sharedValue.onValueChanged += action;
                    break;
            }
        }

        public void RemoveListener(Action<T> action)
        {
            switch (_ReferenceType)
            {
                case ReferenceType.value:
                    onValueChanged -= action;
                    break;
                case ReferenceType.global:
                    sharedValue.onValueChanged -= action;
                    break;
                case ReferenceType.instanced:
                    SharedValue<T> castSharedVal = (SharedValue<T>)InstanceGroup.GetInstance(sharedValue);
                    castSharedVal.onValueChanged -= action;
                    break;
                case ReferenceType.mono:
                    monoValue.RemoveListener(action);
                    break;

                default:
                    sharedValue.onValueChanged -= action;
                    break;
            }
        }
    }
}
