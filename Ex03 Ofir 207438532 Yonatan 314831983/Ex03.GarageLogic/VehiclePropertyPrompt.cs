namespace Ex03.GarageLogic
{
    public class VehiclePropertyPrompt
    {
        private string m_Key;
        private string m_Prompt;

        public VehiclePropertyPrompt(string i_Key, string i_Prompt)
        {
            m_Key = i_Key;
            m_Prompt = i_Prompt;
        }

        public string Key
        {
            get
            {
                return m_Key;
            }
        }

        public string Prompt
        {
            get
            {
                return m_Prompt;
            }
        }
    }
}
