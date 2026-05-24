using System;

namespace Ex03.GarageLogic
{
    public class ValueRangeException : Exception
    {
        private float m_MaxValue;
        private float m_MinValue;

        public ValueRangeException(float i_MinValue, float i_MaxValue, string i_Message)
            : base(i_Message)
        {
            m_MinValue = i_MinValue;
            m_MaxValue = i_MaxValue;
        }

        public float MaxValue
        {
            get { return m_MaxValue; }
        }

        public float MinValue
        {
            get { return m_MinValue; }
        }
    }
}