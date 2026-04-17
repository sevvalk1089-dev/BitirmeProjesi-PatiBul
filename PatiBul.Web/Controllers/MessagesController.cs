using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiBul.Data.Context;
using PatiBul.Entity.Entities;

namespace PatiBul.Web.Controllers
{
    [Authorize]
    public class MessagesController : Controller
    {
        private readonly PatiBulDbContext _context;
        private readonly UserManager<User> _userManager;

        public MessagesController(PatiBulDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Konuşma listesi
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var unreadCount = await _context.Messages
                .CountAsync(m => m.ReceiverId == userId && !m.IsRead);

            ViewBag.UnreadCount = unreadCount;

            var conversations = await _context.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .GroupBy(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Select(g => new
                {
                    OtherUserId = g.Key,
                    LastMessage = g.OrderByDescending(m => m.SentAt).First()
                })
                .ToListAsync();

            var result = new List<(User OtherUser, Message LastMessage)>();
            foreach (var conv in conversations)
            {
                var otherUser = await _userManager.FindByIdAsync(conv.OtherUserId);
                if (otherUser != null)
                    result.Add((otherUser, conv.LastMessage));
            }

            return View(result);
        }

        // Sohbet ekranı
        public async Task<IActionResult> Conversation(string otherUserId)
        {
            var userId = _userManager.GetUserId(User);

            var messages = await _context.Messages
                .Where(m =>
                    (m.SenderId == userId && m.ReceiverId == otherUserId) ||
                    (m.SenderId == otherUserId && m.ReceiverId == userId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            // Gelen mesajları okundu olarak işaretle
            var unreadMessages = messages
                .Where(m => m.ReceiverId == userId && !m.IsRead)
                .ToList();

            foreach (var msg in unreadMessages)
            {
                msg.IsRead = true;
            }
            await _context.SaveChangesAsync();

            var otherUser = await _userManager.FindByIdAsync(otherUserId);

            ViewBag.CurrentUserId = userId;
            ViewBag.OtherUser = otherUser;
            ViewBag.OtherUserId = otherUserId;

            return View(messages);
        }

        // Mesaj gönder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(string receiverId, string content)
        {
            var senderId = _userManager.GetUserId(User);

            var message = new Message
            {
                SenderId = senderId!,
                ReceiverId = receiverId,
                Content = content,
                SentAt = DateTime.Now,
                IsRead = false
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return RedirectToAction("Conversation", new { otherUserId = receiverId });
        }
    }
}