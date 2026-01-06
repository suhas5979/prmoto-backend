using Microsoft.EntityFrameworkCore;
using PaynowAPI.Objects.DbModel;
using PaynowAPI.Objects.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.DataAccess.DataAccess
{
    public class DMTDbContext : DbContext
    {

        public DMTDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<AgentDbModel> Agent { get; set; }
        public DbSet<FundTransferDbModel> FundTranser { get; set; }

        public DbSet<CustomerDbModel> Customer { get; set; }
        public DbSet<CustomerBalanceDbModel> CustomerBalance { get; set; }

        public DbSet<BeneficiaryOTPDbModel> BeneficiaryOTP { get; set; }

        public DbSet<BeneficiaryDbModel> Beneficiary { get; set; }

        public DbSet<BeneficiaryBalanceDbModel> BeneficiaryBalance { get;set;}
    }
}