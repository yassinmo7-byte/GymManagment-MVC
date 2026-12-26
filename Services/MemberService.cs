using AutoMapper;
using MVC_GYM_WEB.IServices;
using MVC_GYM_WEB.Repositories.Interfaces;
using MVC_GYM_WEB.ViewModels;
using MVC_GYM_WEB.Entities;
namespace MVC_GYM_WEB.Services
{
    public class MemberService : IMemberService

    {

        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMemberShipRepository _memberShipRepository;

        public MemberService(IMemberRepository memberRepository,IMapper mapper,IMemberShipRepository memberShipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _memberShipRepository = memberShipRepository;
        }

       

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken cancellationToken = default)
        {

            
            var members = await _memberRepository.GetAllAsync(cancellationToken);

            //var memberViewModel = members.Select(m => new MemberViewModel()
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Phone = m.Phone,
            //    Photo = m.Photo,
            //    Email = m.Email,
            //    Gender = m.Gender.ToString()


            //});
            //return memberViewModel;


            // Mappping source the member and the Destination is the memberViewMode
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id,CancellationToken cancellation = default)
        {
            var now = DateTime.UtcNow;

            var member = await _memberRepository.GetByIdWithCurrentOrUpcomingMemberhsipAsync(id, now,cancellation);

            if (member is null)
            {
                return null;
            }

            //var memberDetailsViewModel = new MemberDetailsViewModel()
            //{

            //    Id = member.Id,
            //    Name = member.Name,
            //    Photo = member.Photo,
            //    Phone = member.Phone,
            //    Email = member.Email,
            //    Gender= member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
            //    PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
            //    MembershipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MembershipStatus = member.MemberSubscriptions.FirstOrDefault ()is null ? null:
            //    member .MemberSubscriptions.FirstOrDefault()?.Status



            //};

            //return memberDetailsViewModel;


            return _mapper.Map<MemberDetailsViewModel>(member);





        }


        public async Task<bool> CreateAsync(CreateMemberViewModel model, CancellationToken cancellation)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);

            //Member must be older than 16
            //Email and Phone must be Unique 

            if (!isOldEnough)
            {
                return false;

            }


            if (await _memberRepository.AnyAsync(x => x.Email == model.Email, cancellation) ||await _memberRepository.AnyAsync(x => x.Phone == model.Phone, cancellation))
            {
                return false;
            }


            var memberToCreate = _mapper.Map<Member>(model);

            var result = await _memberRepository.AddAsync(memberToCreate, cancellation) > 0;
             return result;



        }

        public async Task<UpdateMemberViewModel> GetToUpdate (int id ,CancellationToken cancellation)
        {

            
            var memberToUpdate = await _memberRepository.FirstOrDefaultAsync(x => x.Id == id,false,cancellation);
            if (memberToUpdate is null)
            {

                return null;
            }


            return _mapper.Map<UpdateMemberViewModel>(memberToUpdate);


        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken cancellation)
        {


            var EmailExist = await _memberRepository.AnyAsync(x => x.Email == model.Email && x.Id != id, cancellation);

            if (EmailExist)
                return false;

            var PhoneExist = await _memberRepository.AnyAsync(x => x.Phone == model.Phone && x.Id != id, cancellation);
            if (PhoneExist)
                return false;


            var member = await _memberRepository.FirstOrDefaultAsync(x => x.Id == id,true, cancellation);

            if (member is null)
                return false;


           _mapper.Map(model, member);

            member.UpdatedAt = DateTime.UtcNow;


           return await _memberRepository.UpdateAsync(cancellation)>0;

        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken cancellation)
        {
           
            //Check Active MemberShip

            var hasActiveMemberShip= await _memberShipRepository.AnyAsync(m=> m.MemberId == id && m.EndDate < DateTime.Now, cancellation);

            if (hasActiveMemberShip)
               return false;
            

            //Remove


            var member = await _memberRepository.FirstOrDefaultAsync(x=> x.Id  == id,true, cancellation);

            return await _memberRepository.DeleteAsync(member, cancellation) > 0;
        }
    }
}
