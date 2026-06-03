using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class TravelExpensesConfigurations : EntityTypeConfiguration<TravelExpenses>
    {
        public TravelExpensesConfigurations()
        {
            this.ToTable("Tb_TravelExpenses");
            this.HasKey(m => m.Id);
            this.Property(c => c.Folio).IsRequired();
            
            
            this.HasRequired(s => s.Company)
                .WithMany(c => c.TravelExpenses)
                .HasForeignKey(c => c.CompanyId_FK);

            this.HasRequired(s => s.Currency)
                .WithMany(c => c.TravelExpenses)
                .HasForeignKey(c => c.CurrencyId_FK);

            this.HasRequired(s => s.CityOrigin)
                .WithMany(c => c.TravelExpensesOrigin)
                .HasForeignKey(c => c.OriginId_FK);

            this.HasRequired(s => s.CityDestination)
                .WithMany(c => c.TravelExpensesDestination)
                .HasForeignKey(c => c.DestinationId_FK);

            this.HasRequired(s => s.ContractExceptionService)
               .WithMany(c => c.TravelExpenses)
               .HasForeignKey(c => c.ContractExcepcionServiceId_FK);

           this.HasOptional(s => s.TypeOfTransport)
                .WithMany(c => c.TravelExpenses)
                .HasForeignKey(c => c.TypeTransportId_Fk);

            this.HasRequired(s => s.User)
                .WithMany(c => c.TravelExpenses)
                .HasForeignKey(c => c.Created_User);

            this.HasOptional(m => m.TravelExpensesExpenseAccount)
                .WithRequired(m => m.TravelExpenses);

            this.Property(c => c.TypeDiem).IsRequired();
            this.Property(c => c.Status).IsRequired();
            this.Property(c => c.Flights).IsRequired();
            this.Property(c => c.PerDiemLodging).IsOptional();
            this.Property(c => c.Lodging).IsRequired();
            this.Property(c => c.AccommodaAtionmount).IsOptional();
            this.Property(c => c.DateDeparture).IsRequired();
            this.Property(c => c.DateReturn).IsRequired();
            this.Property(c => c.Reason).IsRequired();
            this.Property(c => c.Transport).IsRequired();
            this.Property(c => c.Food).IsRequired();
            this.Property(c => c.Taxis).IsRequired();
            this.Property(c => c.ExpensesPurchaseCash).IsRequired();
            this.Property(c => c.TravelDays).IsRequired();
            this.Property(c => c.TransportAmount).IsOptional();
            this.Property(c => c.FoodAmount).IsOptional();
            this.Property(c => c.TaxisAmount).IsOptional();
            this.Property(c => c.TollboothAmount).IsOptional();
            this.Property(c => c.CashAmount).IsOptional();
            this.Property(c => c.TotalDepositAmount).IsOptional();
            this.Property(c => c.ExtraAmount).IsOptional();
            this.Property(c => c.TotalExpenditureProject).IsOptional();

            this.Property(c => c.AdminTechnicians_LastObservations).IsOptional().HasMaxLength(300);
            this.Property(c => c.Administration_LastObservations).IsOptional().HasMaxLength(300);
            this.Property(c => c.Reservations_Observations).IsOptional().HasMaxLength(300);
            this.Property(c => c.TravelAllowance_Observations).IsOptional().HasMaxLength(300);
            this.Property(c => c.TravelAllowance_File).IsOptional().HasMaxLength(250);
            this.Property(c => c.ExpenseAccount_LastObservations).IsOptional().HasMaxLength(300);

            //this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
