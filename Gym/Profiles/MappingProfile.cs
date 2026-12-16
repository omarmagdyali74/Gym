using AutoMapper;
using Gym.Entity;
using Gym.ViewModels.Member;
using Gym.Models;
using Gym.ViewModels.Trainer;
using System.Drawing.Text;
using Gym.ViewModels.Memberships;
using Gym.ViewModels.Session;

namespace Gym.Profiles

   
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            // Mapping Member
            MapMember();
         
          // Mapping Trainer
           MapTrainer();


            //Mapping Membership
            MapMemberShip();

            //mapping sessions
            MapSession();

        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>().ForMember(d => d.Gender, opt => opt.MapFrom(s => s.gender.ToString()));

            CreateMap<Member, MemberDeatailsviewmodel>().
                ForMember(d => d.Gender, opt => opt.MapFrom(s => s.gender.ToString()))
                .ForMember(d => d.Address, opt => opt.MapFrom(s => $" {s.address.BuildingNumber} - {s.address.Street} - {s.address.City}"))
                .ForMember(d => d.DOb, opt => opt.MapFrom(s => s.DateOfBirth.ToString()))
                .ForMember(d => d.planname, opt => opt.MapFrom(s => s.plans != null && s.plans.Any() ? s.plans.FirstOrDefault()!.Plan.Name : "NoPlans"))
                .ForMember(d => d.Membershipstatus, opt => opt.MapFrom(s => s.plans != null && s.plans.Any() ? s.plans.FirstOrDefault()!.Status : "NOoPlans"))
                .ForMember(d => d.MembershipstartDate, opt => opt.MapFrom(s => s.plans != null && s.plans.Any() ? s.plans.FirstOrDefault()!.StartDate.ToString() : "NoPlans"))
                .ForMember(d => d.MembershipendtDate, opt => opt.MapFrom(s => s.plans != null && s.plans.Any() ? s.plans.FirstOrDefault()!.EndDate.ToString() : "NoPlans"));

            CreateMap<Member, Updatememberviewmodl>().ForMember(d => d.Buildingnumber, opt => opt.MapFrom(s => s.address.BuildingNumber))
                .ForMember(d => d.City, opt => opt.MapFrom(s => s.address.City))
                .ForMember(d => d.Street, opt => opt.MapFrom(s => s.address.Street));

            CreateMap<Creatememberviewmodel, Member>().ForMember(d => d.address, opt => opt.MapFrom(s => new Address()
            {
                City = s.City,
                Street = s.Street,
                BuildingNumber = s.Buildingnumber
            })).ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => s.Dob));
        }
        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
              .ForMember(d => d.Address, opt => opt.MapFrom(s => $" {s.address.BuildingNumber} - {s.address.Street} - {s.address.City}"))
              .ForMember(d => d.Speciality, opt => opt.MapFrom(s => s.Speciality.ToString()));



            CreateMap<CreateTrainerViewModel, Trainer>()
                 .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => s.Dob))
                 .ForMember(d => d.HireDate, opt => opt.MapFrom(s => DateTime.Today))
                .ForMember(d => d.address, opt => opt.MapFrom(s => new Address
                {
                    City = s.City,
                    Street = s.Street,
                    BuildingNumber = s.Buildingnumber

                }));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.gender.ToString()))
                 .ForMember(d => d.Speciality, opt => opt.MapFrom(s => s.Speciality.ToString()))
                .ForMember(d => d.DOB, opt => opt.MapFrom(s => s.DateOfBirth.ToString("dd/MM/yyyy"))).
                 ForMember(d => d.Address, opt => opt.MapFrom(s => $" {s.address.BuildingNumber} - {s.address.Street} - {s.address.City}"))
                .ForMember(d => d.HireDate, opt => opt.MapFrom(s => s.HireDate.ToString()))
                .ForMember(d => d.Sessions, opt => opt.MapFrom(s => s.sessions != null && s.sessions.Any() ? s.sessions.FirstOrDefault()!.Description : "No Sessions"));


            CreateMap<Trainer, UpdateTrainerViewModel>()

            .ForMember(d => d.City, opt => opt.MapFrom(s => s.address.City))
            .ForMember(d => d.Street, opt => opt.MapFrom(s => s.address.Street))
            .ForMember(d => d.Buildingnumber, opt => opt.MapFrom(s => s.address.BuildingNumber));


        }
        private void MapMemberShip()
        {
            CreateMap<Membership, MembershipsViewModel>()
                 .ForMember(d => d.MemberName, opt => opt.MapFrom(s => s.Member.Name))
                 .ForMember(d => d.PlanName, opt => opt.MapFrom(s => s.Plan.Name));


            CreateMap<Member, MembersSelectViewModel>();
            CreateMap<Plan, PlanSelectViewModel>();
        }
        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>().ForMember(d => d.TrainerName, opt => opt.MapFrom(s => s.Trainer.Name));
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Session,SessionDetailsViewModel>().ForMember(d=>d.TrainerName,opt=>opt.MapFrom(s => s.Trainer.Name));
        }

    }
}
