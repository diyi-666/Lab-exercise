using System;

namespace CSharpLabExercises
{
    // 定义Car类
    class Car
    {
        // 私有数据成员（封装）
        private string _make;
        private string _model;
        private string _colour;
        private string _registrationNumber;

        // 构造函数：初始化所有数据成员
        public Car(string make, string model, string colour, string registrationNumber)
        {
            // 调用属性的setter，确保make的赋值符合验证规则
            Make = make;
            _model = model;
            _colour = colour;
            _registrationNumber = registrationNumber;
        }

        // 1. ReadOnly属性：RegistrationNumber（只能读取，不能修改）
        public string RegistrationNumber
        {
            get { return _registrationNumber; }
        }

        // 2. Make属性：只能在有值（非空/非空白）时设置
        public string Make
        {
            get { return _make; }
            set
            {
                // 验证：只有当输入有值时才赋值
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _make = value;
                }
                else
                {
                    Console.WriteLine("Make不能为空或空白！");
                }
            }
        }

        // 3. Model属性：读写权限（无额外验证）
        public string Model
        {
            get { return _model; }
            set { _model = value; }
        }

        // 4. Colour属性：读写权限（无额外验证）
        public string Colour
        {
            get { return _colour; }
            set { _colour = value; }
        }

        // 方法：输出汽车信息（返回字符串形式）
        public string GetCarInfo()
        {
            return $"汽车信息：\n品牌(Make)：{_make}\n型号(Model)：{_model}\n颜色(Colour)：{_colour}\n车牌号(Registration Number)：{_registrationNumber}";
        }
    }

    // 测试Car类的主程序
    class CarClassDemo
    {
        static void Main(string[] args)
        {
            // 创建Car对象（通过构造函数初始化）
            Car myCar = new Car("Toyota", "Camry", "White", "ABC123");

            // 1. 读取所有属性（包括ReadOnly的RegistrationNumber）
            Console.WriteLine("初始汽车信息：");
            Console.WriteLine(myCar.GetCarInfo());

            // 2. 尝试修改Make属性（输入有效值）
            myCar.Make = "Honda";
            // 尝试修改Make属性（输入无效值，验证生效）
            myCar.Make = "";

            // 3. 尝试修改RegistrationNumber（编译错误，因为是ReadOnly属性）
            // myCar.RegistrationNumber = "XYZ789"; // 注释：解除注释会编译失败

            // 4. 修改Model和Colour属性
            myCar.Model = "Accord";
            myCar.Colour = "Black";

            // 输出修改后的汽车信息
            Console.WriteLine("\n修改后的汽车信息：");
            Console.WriteLine(myCar.GetCarInfo());
        }
    }
}