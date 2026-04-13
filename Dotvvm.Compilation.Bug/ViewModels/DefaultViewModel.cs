using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotVVM.Framework.ViewModel;

namespace Dotvvm.Compilation.Bug.ViewModels
{
    public class DefaultViewModel : MasterPageViewModel
    {

		public string Title { get; set;}
		public TestEnum TestProperty { get; set;}

		public DefaultViewModel()
		{
			Title = "Hello from DotVVM!";
		}

    }

	public enum  TestEnum
	{
		First,
		Second,
		Third
    }
}
