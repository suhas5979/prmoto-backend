using PaynowAPI.DataAccess.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.DataAccess.DataAccess.UnitOfWorks
{
	public interface IUnitOfWork
	{
		IGenericRepository<T> Repository<T>() where T : class;

		Task<int> Commit();

		void Rollback();
	}
}
