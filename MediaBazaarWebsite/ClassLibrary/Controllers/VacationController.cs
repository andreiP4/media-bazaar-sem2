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

		public Vacation[] ReadAllEndDate(int id)
		{
			return vacationController.ReadAllByMemberEndDate(id);
		}

		public Vacation[] ReadAllByMember(int id)
		{
			return vacationController.ReadAllByMember(id);
		}

		public Vacation ReadById(int id)
		{
			return vacationController.ReadById(id);
		}

		public Vacation[] Filter(Vacation[] vacations, string filter)
		{
			List<Vacation> results = new();

			switch (filter)
			{
				case "Start Date Ascending":
					{
						results = vacations.ToList();
						break;
					}
				case "Start Date Descending":
					{
						for (int i = vacations.Length - 1; i >= 0; i--)
						{
							results.Add(vacations[i]);
						}
						break;
					}
				case "End Date Ascending":
					{
						results = ReadAllEndDate(vacations[0].Employee.Id).ToList();
						break;
					}
				case "End Date Descending":
					{
						for (int i = ReadAllEndDate(vacations[0].Employee.Id).Length - 1; i >= 0; i--)
						{
							results.Add(ReadAllEndDate(vacations[0].Employee.Id)[i]);
						}
						break;
					}
				case "Pending":
					{
						foreach (Vacation vacation in vacations)
						{
							if (vacation.Pending)
							{
								results.Add(vacation);
							}
						}
						break;
					}
				case "Approved":
					{
						foreach (Vacation vacation in vacations)
						{
							if (vacation.Approved)
							{
								results.Add(vacation);
							}
						}
						break;
					}
				case "Rejected":
					{
						foreach (Vacation vacation in vacations)
						{
							if (!vacation.Approved && !vacation.Pending)
							{
								results.Add(vacation);
							}
						}
						break;
					}
				case "All Vacations":
					{
						results = vacations.ToList();
						break;
					}
			}
			return results.ToArray();
		}
	}
}
