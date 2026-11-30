using System;
using System.Security.Cryptography.X509Certificates;

namespace Domain.Entities
{
	public abstract class BaseEntity
	{
		public int Id { get; set; }
		public DateTime CreatedTime { get; set; } = DateTime.Now;
        public BaseEntity()
		{
			
		}
	}
}
