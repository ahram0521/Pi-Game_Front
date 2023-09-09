// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("055p1EwFR0uHVm/XWSAsiCP/P6RPIbjViNuZCZBnAjIptEJsnycUiWpB0dFTl4G34XG1I1SqgQoumJvM/RxMZA+/VDHEMKUQm0rfjZiI1YlGF436fgtVNiZl5qvHEKGzE2BS85o3ZtxR5TMVoun0FqRoxA6shiSOtKmxC3/JA3Ceb36vXAkf14JE92QMe0FsUaot23qKNlUmhFwCJGnKICOREjEjHhUaOZVbleQeEhISFhMQ+hk4YuCyl5wsKyEkszfnwhHUV4J0gt4Sd+1k9btk4gPbhxXJue3oabHuOeWyd/Ix2FHGe6b8CbKDMbPBc82gbKNEKbwwUuS6eDh73JxnUm6REhwTI5ESGRGREhITjuUq/LUY8foOEVnk1aY+dBEQEhMS");
        private static int[] order = new int[] { 10,13,8,9,12,7,6,7,10,9,11,12,12,13,14 };
        private static int key = 19;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
