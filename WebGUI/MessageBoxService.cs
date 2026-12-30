using System.Windows;

namespace WebGUI
{
    /// <summary>
    /// Visar meddelanderutor som i WPF. MessageBox.Show blockerar i WPF, så flera
    /// meddelanden i rad köas och visas ett i taget.
    /// </summary>
    public class MessageBoxService
    {
        public static MessageBoxService Instance { get; } = new MessageBoxService();

        public record Message(string Text, string Caption, MessageBoxImage Icon);

        private readonly Queue<Message> _queue = new();

        public Message? Current => _queue.Count > 0 ? _queue.Peek() : null;

        public event Action? Changed;

        public void Show(string text, string caption, MessageBoxImage icon)
        {
            _queue.Enqueue(new Message(text, caption, icon));
            Changed?.Invoke();
        }

        public void Close()
        {
            if (_queue.Count > 0)
            {
                _queue.Dequeue();
            }
            Changed?.Invoke();
        }
    }
}
