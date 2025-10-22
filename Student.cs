using System;

namespace Lab02MainForm
{
    [Serializable]
    public class Student
    {
        public string Name { get; set; } = "";
        public int ID { get; set; }
        public string Phone { get; set; } = "";
        public float Course1 { get; set; }
        public float Course2 { get; set; }
        public float Course3 { get; set; }
        public float Average { get; set; }
    }
}
