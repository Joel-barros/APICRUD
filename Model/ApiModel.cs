using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Model
{
    public class ApiModel
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public int Age { get; private set; }

        public ApiModel(string name, int age)
        {
            Id = Guid.NewGuid();
            Name = name;
            Age = age;            
        }

        public void ChangeName(string name)
        {
            Name = name;
        }
        public void ChangeAge(int age)
        {
            Age = age;
        }
    }
}