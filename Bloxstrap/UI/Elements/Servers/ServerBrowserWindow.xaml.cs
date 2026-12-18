using Bloxstrap.Accounts;
using Bloxstrap.UI.ViewModels.Servers;

namespace Bloxstrap.UI.Elements.Servers
{
    public partial class ServerBrowserWindow
    {
        public ServerBrowserWindow(long placeId)
        {
            // Auto-detect placeId from live sessions if not provided
            if (placeId == 0)
            {
                var sessions = LiveSessions.List().Where(s => s.PlaceId > 0).OrderByDescending(s => s.Joined).ToList();
                if (sessions.Count > 0)
                    placeId = sessions[0].PlaceId;
            }

            DataContext = new ServerBrowserViewModel(placeId);
            InitializeComponent();
        }
    }
}
