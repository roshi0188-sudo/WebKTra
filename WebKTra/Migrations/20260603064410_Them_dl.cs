using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebKTra.Migrations
{
    /// <inheritdoc />
    public partial class Them_dl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Khai báo biến dùng cho hàm Up
            string sampleStudentId = "student-sample-id-001";

            // 1. Chèn dữ liệu mẫu vào bảng Categories
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Công nghệ phần mềm" },
                    { 2, "Trí tuệ nhân tạo" },
                    { 3, "Hệ thống thông tin" }
                });

            // 2. Chèn 10 học phần mẫu (Hình ảnh trỏ về /images/...) để test phân trang 5 môn/trang
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Name", "Image", "Credits", "Lecturer", "CategoryId" },
                values: new object[,]
                {
                    // --- Trang 1 (5 môn đầu) ---
                    { 1, "Lập trình ASP.NET Core MVC", "/images/asp.jpg", 3, "ThS. Nguyễn Văn A", 1 },
                    { 2, "Phân tích và Thiết kế Hệ thống", "/images/pttk.jpg", 3, "TS. Trần Thị B", 1 },
                    { 3, "Cơ sở dữ liệu nâng cao", "/images/csdl.jpg", 3, "ThS. Lê Hoàng C", 3 },
                    { 4, "Phát triển ứng dụng di động", "/images/ptud.jpg", 4, "ThS. Phạm Minh D", 1 },
                    { 5, "Kiến trúc và Thiết kế Phần mềm", "/images/tkpm.png", 3, "PGS.TS. Vũ Bá E", 1 },
                    
                    // --- Trang 2  ---
                    { 6, "Nhập môn Trí tuệ nhân tạo", "/images/ttnt.jpg", 4, "TS. Đặng Minh G", 2 },
                    { 7, "Kiểm thử phần mềm", "/images/kt.jpg", 3, "TS. Trịnh Văn K", 1 }
                });

            // 3. Tạo một tài khoản Sinh viên mẫu trong AspNetUsers
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnabled", "AccessFailedCount" },
                values: new object[]
                {
                    sampleStudentId,
                    "sinhvien@hutech.edu.vn",
                    "SINHVIEN@HUTECH.EDU.VN",
                    "sinhvien@hutech.edu.vn",
                    "SINHVIEN@HUTECH.EDU.VN",
                    true,
                    "AQAAAAIAAYagAAAAEOf...",
                    Guid.NewGuid().ToString(),
                    Guid.NewGuid().ToString(),
                    false,
                    false,
                    true,
                    0
                });

            // 4. Chèn dữ liệu mẫu vào bảng Enrollments
            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "Id", "UserId", "CourseId", "EnrollDate" },
                values: new object[,]
                {
                    { 1, sampleStudentId, 1, new DateTime(2026, 6, 1, 8, 0, 0) },
                    { 2, sampleStudentId, 2, new DateTime(2026, 6, 2, 9, 30, 0) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
