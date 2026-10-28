using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.BookingViewModels;
using GymManagement.BLL.ViewModels.MembershipViewModels;
using GymManagement.BLL.ViewModels.SessionViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions =await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(s => s.EndDate >= DateTime.UtcNow,ct);
            var mappedSessions = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            foreach (var session in mappedSessions)
            {
                session.AvailableSlots =  session.Capacity - (await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id,ct));
            }
            return mappedSessions;
        }

        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var bookings =await _unitOfWork.BookingRepository.GetBySessionIdAsync(sessionId, ct);
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            return bookings.Select(booking => new MemberForSessionViewModel
            {
                MemberId = booking.MemberId,
                SessionId = booking.SessionId,
                MemberName = booking.Member.Name,
                BookingDate = booking.CreatedAt,
                IsAttended = session?.StartDate > DateTime.Now ? booking.IsAttended : false
            }).ToList();

        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(int sessionId, CancellationToken ct = default)
        {
            var bookings =await _unitOfWork.BookingRepository.GetAllAsync(b => b.SessionId == sessionId, false, ct);
            var bookedMemberIds = bookings.Select(b => b.MemberId);
            var availbleMEmbers = await _unitOfWork.GetRepository<Member>().GetAllAsync(m => !bookedMemberIds.Contains(m.Id));
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(availbleMEmbers);
        }

        public async Task<Result> CreateBookingAsync(CreateBookingViewModel model, CancellationToken ct = default)
        {
           var session = await _unitOfWork.SessionRepository.GetByIdAsync(model.SessionId, ct);
            if(session is null)
                return Result.NotFound("Session not found");
            if(session.StartDate <= DateTime.UtcNow)
                return Result.Fail("You cannot book a session that has already started");

            var membership =await _unitOfWork.MembershipRepository.AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.UtcNow, ct);
            if(!membership)
                return Result.Fail("You don't have an active membership");
            var alreadyBooked = await _unitOfWork.BookingRepository.AnyAsync(b => b.MemberId == model.MemberId && b.SessionId == model.SessionId, ct);
            if (alreadyBooked)
                return Result.Fail("You have already booked this session");

            var bookedSlots = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(model.SessionId, ct);
            if(bookedSlots >= session.Capacity)
                return Result.Fail("This session is fully booked");

            var booking = new Booking
            {
                MemberId = model.MemberId,
                SessionId = model.SessionId,
                IsAttended = false,
                CreatedAt = DateTime.UtcNow
            };

             _unitOfWork.BookingRepository.Add(booking);
            return await _unitOfWork.SaveChangesAsync(ct) > 0 ? Result.Ok() : Result.Fail("Failed to create booking");

        }
        public async Task<Result> CancelBookingAsync(int memberId, int sessionId, CancellationToken ct = default)
        {

            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if(session is null)
                return Result.NotFound("Session not found");
            if(session.StartDate <= DateTime.UtcNow)
                return Result.Fail("You cannot cancel a booking for a session that has already started");
            var booking = await _unitOfWork.BookingRepository.FirstOrDefaultAsync(b => b.MemberId == memberId && b.SessionId == sessionId, false, ct);
            if (booking is null)
                return Result.NotFound("Booking not found");

            _unitOfWork.BookingRepository.Delete(booking);
            return await _unitOfWork.SaveChangesAsync(ct) > 0 ? Result.Ok() : Result.Fail("Failed to cancel booking");
        }



        public async Task<Result> MarkAttendedAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
            var booking =await _unitOfWork.BookingRepository.FirstOrDefaultAsync(b => b.MemberId == memberId && b.SessionId == sessionId, false, ct);
            if(booking is null)
                return Result.NotFound("Booking not found");
            booking.IsAttended = true;
            booking.UpdatedAt = DateTime.Now;
            _unitOfWork.BookingRepository.Update(booking);
            return await _unitOfWork.SaveChangesAsync(ct) > 0 ? Result.Ok() : Result.Fail("Failed to mark attended");
        }
    }
}
