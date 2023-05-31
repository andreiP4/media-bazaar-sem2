using ClassLibrary.Classes;
using ClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Controllers
{
	public class VacationController
	{
		private IVacationController vacationController;
		public VacationController(IVacationController vacationDal) 
		{ 
			vacationController = vacationDal;
		}

		public bool Create(Vacation vacation)
		{
			return vacationController.Create(vacation);
		}

		public bool Update(Vacation vacation)
		{
			return vacationController.Update(vacation);
		}

		public bool Delete(Vacation vacation)
		{
			return vacationController.Delete(vacation);
		}

		public Vacation[] ReadAll()
		{
			return vacationController.ReadAll();
		}

		public Vacation[] ReadAllByMember(int id)
		{
			return vacationController.ReadAllByMember(id);
		}

		public Vacation ReadById(int id)
		{
			return vacationController.ReadById(id);
		}
	}
}
