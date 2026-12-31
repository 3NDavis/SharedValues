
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
   
   
   
using UnityEngine;

namespace SharedValues.Upgradable
{
    [CreateAssetMenu(menuName = "Shared Values/Upgradable/Value Modifer/Vector3", fileName = "SharedValMod_V3_Name")]
    public class ValueModifierVector3 : ValueModifierFloat
    {
        [SerializeField] Vector3Value vectorVariableToModify = Vector3Value.Magnitude;

/// <param name="baseValue"></param>
/// <returns>A vector with the same direction and a modified magnitude based on the modification type</returns>
        public Vector3 GetModifiedVector3(Vector3 baseValue, float modificationDomain, bool forceMagnitude = false)
        {
            if (forceMagnitude)
            {
                float magnitude = baseValue.magnitude;
                magnitude = GetModifiedFloat(magnitude, modificationDomain);

                return baseValue.normalized * magnitude;
            }
                
            switch (vectorVariableToModify)
            {
                case Vector3Value.Magnitude:
                    float magnitude = baseValue.magnitude;
                    magnitude = GetModifiedFloat(magnitude, modificationDomain);

                    return baseValue.normalized * magnitude;

                case Vector3Value.X:
                    float x = baseValue.x;
                    x = GetModifiedFloat(x, modificationDomain);
                    return new Vector3(x, baseValue.y, baseValue.z);

                case Vector3Value.Y:
                    float y = baseValue.y;
                    y = GetModifiedFloat(y, modificationDomain);
                    return new Vector3(baseValue.x, y, baseValue.z);

                case Vector3Value.Z:
                    float z = baseValue.z;
                    z = GetModifiedFloat(z, modificationDomain);
                    return new Vector3(baseValue.x, baseValue.y, z);

                case Vector3Value.XY:
                    float x1 = baseValue.x;
                    x1 = GetModifiedFloat(x1, modificationDomain);
                    float y1 = baseValue.y;
                    y1 = GetModifiedFloat(y1, modificationDomain);
                    return new Vector3(x1, y1, baseValue.z);

                case Vector3Value.XZ:
                    float x2 = baseValue.x;
                    x2 = GetModifiedFloat(x2, modificationDomain);
                    float z1 = baseValue.z;
                    z1 = GetModifiedFloat(z1, modificationDomain);
                    return new Vector3(x2, baseValue.y, z1);
                
                case Vector3Value.YZ:
                    float y2 = baseValue.y;
                    y2 = GetModifiedFloat(y2, modificationDomain);
                    float z2 = baseValue.z;
                    z2 = GetModifiedFloat(z2, modificationDomain);
                    return new Vector3(baseValue.x, y2, z2);
                
                case Vector3Value.XYZ:
                    float x3 = baseValue.x;
                    x3 = GetModifiedFloat(x3, modificationDomain);
                    float y3 = baseValue.y;
                    y3 = GetModifiedFloat(y3, modificationDomain);
                    float z3 = baseValue.z;
                    z3 = GetModifiedFloat(z3, modificationDomain);
                    return new Vector3(x3, y3, z3);

                default:
                    return baseValue;
            }
        }

        private enum Vector3Value
        {
            X,
            Y,
            Z,
            XY,
            XZ,
            YZ,
            XYZ,
            Magnitude
        }
    }
}
