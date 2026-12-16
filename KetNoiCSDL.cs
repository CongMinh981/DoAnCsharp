using Microsoft.Data.SqlClient;

namespace QuanLySinhVienCS
{
    public class KetNoiCSDL
    {
        private static string chuoiKetNoi =
            @"Data Source=.;Initial Catalog=QuanLySinhVien;Integrated Security=True;Trust Server Certificate=True";

        public static SqlConnection TaoKetNoi() 
        {
            return new SqlConnection(chuoiKetNoi);
        }
    }
}