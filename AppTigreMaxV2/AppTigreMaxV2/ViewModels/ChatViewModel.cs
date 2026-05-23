using AppTigreMaxV2.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using SharedResources.Data;
using SharedResources.Models;
using System.Collections.ObjectModel;

namespace AppTigreMaxV2.ViewModels
{
    [QueryProperty(nameof(TutoringId), "TutoringId")]
    public partial class ChatViewModel : BaseViewModel
    {
        [ObservableProperty] private int _tutoringId;
        [ObservableProperty] private TutoringModel? _currentTutoring;
        [ObservableProperty] private ObservableCollection<MessageModel> _messages = new();
        [ObservableProperty] private string _newMessage = string.Empty;
        [ObservableProperty] private UserModel? _otherUser;

        private readonly DataContext _dataContext;
        private readonly SessionService _sessionService;
        private int _currentUserId;

        public ChatViewModel(DataContext dataContext, SessionService sessionService)
        {
            _dataContext = dataContext;
            _sessionService = sessionService;
        }

        partial void OnTutoringIdChanged(int value)
        {
            if (value > 0) _ = InitializeAsync(value);
        }

        public async Task InitializeAsync(int tutoringId)
        {
            _currentUserId = _sessionService.GetCurrentUserId();
            CurrentTutoring = await _dataContext.Tutorings
                .AsNoTracking()
                .Include(t => t.Student)
                .Include(t => t.Tutor)
                .Include(t => t.Subject)
                .Include(t => t.Place)
                .FirstOrDefaultAsync(t => t.Id == tutoringId);

            if (CurrentTutoring == null) return;
            OtherUser = _sessionService.IsTutorMode()
                ? CurrentTutoring.Student : CurrentTutoring.Tutor;

            var msgs = await _dataContext.Messages
                .AsNoTracking().Include(m => m.Sender)
                .Where(m => m.TutoringId == tutoringId)
                .OrderBy(m => m.SentAt).ToListAsync();
            Messages = new(msgs);
        }

        [RelayCommand]
        public async Task SendMessageAsync()
        {
            if (string.IsNullOrWhiteSpace(NewMessage) || CurrentTutoring == null) return;
            var message = new MessageModel
            {
                TutoringId = CurrentTutoring.Id,
                SenderId = _currentUserId,
                Content = NewMessage.Trim(),
                SentAt = DateTime.UtcNow
            };
            await _dataContext.Messages.AddAsync(message);
            await _dataContext.SaveChangesAsync();
            message.Sender = await _dataContext.Users.FindAsync(_currentUserId) ?? new();
            Messages.Add(message);
            NewMessage = string.Empty;
        }

        public bool IsMyMessage(MessageModel msg) => msg.SenderId == _currentUserId;

        [RelayCommand]
        public async Task GoBackAsync() => await Shell.Current.GoToAsync("..");
    }
}