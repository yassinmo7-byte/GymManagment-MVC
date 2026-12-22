using MVC_GYM_WEB.IServices;
using MVC_GYM_WEB.Repositories.Interfaces;
using MVC_GYM_WEB.ViewModels;

namespace MVC_GYM_WEB.Services
{
    public class MemberService : IMemberService

    {

        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken cancellationToken = default)
        {

            
            var members = await _memberRepository.GetAllAsync(cancellationToken);

            var memberViewModel = members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Phone = m.Phone,
                Photo = m.Photo,
                Email = m.Email,
                Gender = m.Gender.ToString()


            });
            return memberViewModel;

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id,CancellationToken cancellation = default)
        {
            var now = DateTime.UtcNow;

            var member = await _memberRepository.GetByIdWithCurrentOrUpcomingMemberhsipAsync(id, now,cancellation);

            if (member is null)
            {
                return null;
            }

            var memberDetailsViewModel = new MemberDetailsViewModel()
            {

                Id = member.Id,
                Name = member.Name,
                Photo = member.Photo,
                Phone = member.Phone,
                Email = member.Email,
                Gender= member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
                PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
                MembershipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
                MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
                MembershipStatus = member.MemberSubscriptions.FirstOrDefault ()is null ? null:
                member .MemberSubscriptions.FirstOrDefault()?.Status



            };

            return memberDetailsViewModel;

        }
    }
}
