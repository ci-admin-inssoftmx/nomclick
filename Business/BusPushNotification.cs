using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusPushNotification
    {
        public List<EntPushNotification> GetPushNotificationPorId(int IdEmpleado) {
            List<EntPushNotification> PushNotifications = new DatPushNotification().GetPushNotificationPorId(IdEmpleado);

            return PushNotifications;
        }
    }
}
