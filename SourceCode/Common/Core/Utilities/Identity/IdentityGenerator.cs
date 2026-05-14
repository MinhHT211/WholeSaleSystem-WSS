using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Core.Utilities.Identity
{
    public class IdentityGenerator
    {
        #region "Generate identity for each system"
        public static long GenerateInfoExtraIdentity(long targetKey, int extraKey)
        {
            var infoExtraKey = long.Parse(string.Format("{0}{1}", targetKey.ToString(), extraKey.ToString("D4")));

            return infoExtraKey;
        }

        public static long GenerateRelationship(long accountGroupId, long accountId)
        { return long.Parse(string.Format("{0}{1}", accountGroupId.ToString("D6"), accountId.ToString("D6"))); }

        public static long GeneratePrivilegeIdentityByAccountGroup(long accountInfoId, long functionId, int permission)
        {
            return long.Parse(
                string.Format(
                    "{0}{1}{2}",
                    accountInfoId.ToString("D6"),
                    functionId.ToString("D5"),
                    permission.ToString("D1")));
        }
        #endregion
    }
}
