# QUẢN LÝ CỬA HÀNG THIẾT BỊ CÔNG NGHỆ

Ứng dụng desktop hỗ trợ bán hàng, nhập hàng, quản lý sản phẩm và nhân viên cho cửa hàng thiết bị công nghệ. Đồ án học phần **Lập trình .NET**, xây dựng bằng C#, Windows Forms và SQL Server theo kiến trúc 3-Tier.

| Thông tin | Nội dung |
|---|---|
| Loại ứng dụng | Windows Forms (desktop) |
| Nền tảng | .NET 10 |
| Cơ sở dữ liệu | SQL Server LocalDB – `QuanLyCuaHangThietBiCongNghe` |
| Kiến trúc | 3-Tier: GUI – BUS – DAL, trao đổi dữ liệu bằng DTO |
| Trạng thái | Đang trong quá trình xây dựng và hoàn thiện |

## Mục lục

1. [Giới thiệu dự án](#1-giới-thiệu-dự-án)
2. [Tổng quan chức năng](#2-tổng-quan-chức-năng)
3. [Hình ảnh giao diện phần mềm](#3-hình-ảnh-giao-diện-phần-mềm)
4. [Công nghệ sử dụng](#4-công-nghệ-sử-dụng)
5. [Kiến trúc hệ thống](#5-kiến-trúc-hệ-thống)
6. [Cơ sở dữ liệu](#6-cơ-sở-dữ-liệu)
7. [Cấu trúc thư mục dự án](#7-cấu-trúc-thư-mục-dự-án)
8. [Hướng dẫn cài đặt và chạy chương trình](#8-hướng-dẫn-cài-đặt-và-chạy-chương-trình)
9. [Kiểm thử và kết quả](#9-kiểm-thử-và-kết-quả)
10. [Thành viên thực hiện](#10-thành-viên-thực-hiện)
11. [Định hướng phát triển](#11-định-hướng-phát-triển)

---

## 1. Giới thiệu dự án

### 1.1. Bài toán thực tế

Cửa hàng thiết bị công nghệ kinh doanh nhiều mặt hàng như laptop, màn hình, bàn phím, chuột và tai nghe. Mỗi lần nhập hoặc bán đều làm thay đổi số lượng tồn kho. Khi ghi chép bằng sổ sách hoặc bảng tính rời rạc, cửa hàng dễ gặp các vấn đề:

- Số lượng tồn kho trên sổ không khớp với thực tế do quên cập nhật sau khi nhập hoặc bán.
- Bán vượt quá số lượng đang có.
- Khó xác định nhân viên nào đã lập đơn hàng hoặc phiếu nhập.
- Mất dữ liệu giao dịch cũ khi xóa sản phẩm hoặc nhân viên không còn sử dụng.

### 1.2. Mục đích xây dựng

Dự án hướng đến một phần mềm tập trung, trong đó:

- Tồn kho tự động tăng khi lưu phiếu nhập và tự động giảm khi tạo đơn hàng.
- Mỗi giao dịch gắn với một nhân viên cụ thể.
- Người dùng đăng nhập bằng tài khoản riêng và được phân quyền theo vai trò.
- Sản phẩm, nhân viên ngừng sử dụng chỉ chuyển trạng thái, không bị xóa khỏi cơ sở dữ liệu.

### 1.3. Đối tượng sử dụng

| Đối tượng | Giá trị `VaiTro` | Mô tả |
|---|---|---|
| Người quản lý | `Manager` | Quản lý hồ sơ nhân viên, cấp tài khoản và thực hiện các nghiệp vụ của cửa hàng |
| Nhân viên | `Employee` | Thực hiện các nghiệp vụ hằng ngày: sản phẩm, nhập hàng, bán hàng |

### 1.4. Phạm vi

Phần mềm chạy trên máy tính Windows và kết nối tới SQL Server LocalDB trên cùng máy. Phạm vi hiện tại gồm sáu nhóm nghiệp vụ: đăng nhập, cấp tài khoản, nhân viên, sản phẩm, nhập hàng và lập đơn hàng.

---

## 2. Tổng quan chức năng

### 2.1. Các chức năng đã triển khai

| Nhóm chức năng | Form | Lớp xử lý | Nội dung chính |
|---|---|---|---|
| Đăng nhập | [`FrmLogin`](Source/GUI/Forms/FrmLogin.cs) | `TaiKhoanBUS` | Xác thực tài khoản, kiểm tra trạng thái tài khoản và nhân viên |
| Cấp tài khoản | [`FrmRegister`](Source/GUI/Forms/FrmRegister.cs) | `TaiKhoanBUS` | Tạo tài khoản cho nhân viên chưa có tài khoản |
| Quản lý nhân viên | [`FrmNhanVien`](Source/GUI/Forms/FrmNhanVien.cs) | `NhanVienBUS` | Thêm, cập nhật, ngừng hoạt động, tìm kiếm |
| Quản lý sản phẩm | [`FrmSanPham`](Source/GUI/Forms/FrmSanPham.cs) | `SanPhamBUS` | Thêm, cập nhật, ngừng kinh doanh, tìm kiếm |
| Nhập hàng | [`FrmNhapHang`](Source/GUI/Forms/FrmNhapHang.cs) | `HoaDonNhapBUS`, `NhaCungCapBUS` | Lập phiếu nhập, tăng tồn kho |
| Bán hàng | [`FrmThemDonHang`](Source/GUI/Forms/FrmThemDonHang.cs) | `DonHangBUS` | Lập đơn hàng, giảm tồn kho |
| Trang tổng quan | [`FrmMain`](Source/GUI/Forms/FrmMain.cs) | `PhienDangNhap` | Thẻ truy cập chức năng theo vai trò, đăng xuất |

> [!IMPORTANT]
> `FrmMain` đã được viết nhưng **chưa được nối vào luồng đăng nhập**. Ở phiên bản hiện tại, đăng nhập thành công sẽ mở thẳng `FrmThemDonHang`. Vì vậy, các Form nhân viên, sản phẩm và nhập hàng đã có mã nguồn nhưng chưa mở được khi chạy ứng dụng theo mặc định. Xem [mục 8.7](#87-mở-các-chức-năng-còn-lại) để biết cách mở.

### 2.2. Mô tả chi tiết

**Đăng nhập và quản lý tài khoản**

- Mật khẩu được băm bằng PBKDF2-SHA256 với salt ngẫu nhiên 16 byte và 100.000 vòng lặp; cơ sở dữ liệu không lưu mật khẩu gốc.
- Từ chối đăng nhập khi tài khoản bị khóa hoặc nhân viên đã ngừng hoạt động.
- Chỉ Người quản lý được cấp tài khoản. Tài khoản mới luôn có vai trò `Employee` và mỗi nhân viên có tối đa một tài khoản.
- Tên đăng nhập dài 4–50 ký tự, gồm chữ không dấu, số, dấu chấm hoặc gạch dưới. Mật khẩu có ít nhất 6 ký tự, gồm cả chữ và số, không chứa khoảng trắng.

**Quản lý nhân viên** (chỉ dành cho Người quản lý)

- Mã nhân viên được sinh tự động theo dạng `NV001`, `NV002`…
- Kiểm tra dữ liệu: tuổi từ 18 đến 70, số điện thoại 10 chữ số bắt đầu bằng 0, email đúng định dạng, không trùng số điện thoại hoặc email với nhân viên khác.
- Khi chuyển nhân viên sang "Ngừng hoạt động", tài khoản của người đó bị khóa trong cùng một transaction. Người quản lý không thể tự ngừng hoạt động chính mình.

**Quản lý sản phẩm**

- Mã sản phẩm được sinh tự động theo dạng `SP001`, `SP002`…; sản phẩm mới có tồn kho bằng 0.
- Tồn kho không sửa trực tiếp trên Form mà chỉ thay đổi qua nhập hàng và bán hàng.
- "Ngừng kinh doanh" chuyển trạng thái sản phẩm thay vì xóa, nên lịch sử giao dịch được giữ nguyên.

**Nhập hàng**

- Chọn nhà cung cấp, nhân viên lập phiếu, sau đó thêm nhiều sản phẩm kèm số lượng và giá nhập. Thành tiền và tổng tiền được tính tự động.
- Mã phiếu nhập (`PN001`…) được sinh lại bên trong transaction để tránh trùng mã khi nhiều người cùng lưu.
- Phiếu nhập, chi tiết phiếu và tồn kho được lưu trong một transaction; nếu một bước lỗi thì toàn bộ được hoàn tác.

**Bán hàng**

- Chỉ hiển thị sản phẩm đang kinh doanh và còn tồn kho.
- Cho phép chọn khách hàng có sẵn hoặc khách mua trực tiếp không lưu thông tin.
- Thêm cùng một sản phẩm nhiều lần sẽ được cộng dồn số lượng. Hệ thống kiểm tra tồn kho cả khi thêm vào đơn và khi lưu.
- Đơn hàng, chi tiết đơn và tồn kho được lưu trong một transaction.

**Tra cứu và tìm kiếm**

| Màn hình | Tìm theo |
|---|---|
| Quản lý nhân viên | Mã, họ tên, số điện thoại |
| Quản lý sản phẩm | Mã, tên, loại, thương hiệu |
| Thêm đơn hàng | Mã hoặc tên sản phẩm còn hàng |

### 2.3. Phân quyền

| Chức năng | Người quản lý | Nhân viên |
|---|:---:|:---:|
| Đăng nhập | Có | Có |
| Cấp tài khoản nhân viên | Có | Không |
| Quản lý nhân viên | Có | Không |
| Quản lý sản phẩm | Có | Có |
| Nhập hàng | Có | Có |
| Lập đơn hàng | Có | Có |

Quyền cấp tài khoản và quản lý nhân viên được kiểm tra ở cả GUI lẫn BUS.

### 2.4. Phần mới dừng ở mức dữ liệu

- **Khách hàng:** có bảng `KhachHang` và danh sách chọn khi lập đơn hàng, chưa có Form thêm, sửa hoặc tra cứu khách hàng.
- **Nhà cung cấp:** có bảng `NhaCungCap` và danh sách chọn khi nhập hàng, chưa có Form quản lý.

---

## 3. Hình ảnh giao diện phần mềm

Toàn bộ ảnh dưới đây là ảnh chụp từ ứng dụng của nhóm, lưu trong thư mục [`Documents`](Documents). Nhấn vào ảnh để xem kích thước đầy đủ. Một số ảnh được chụp trong quá trình phát triển nên có thể khác đôi chút so với mã nguồn hiện tại.

### 3.1. Đăng nhập và cấp tài khoản

| Đăng nhập | Đăng kí tài khoản nhân viên |
|:---:|:---:|
| ![Giao diện đăng nhập](Documents/Diagrams/Chapter_3_Form_Design/H%C3%ACnh%203.8.%20Giao%20di%E1%BB%87n%20%C4%91%C4%83ng%20nh%E1%BA%ADp%20%E1%BB%A9ng%20d%E1%BB%A5ng.png) | ![Giao diện đăng kí tài khoản nhân viên](Documents/Diagrams/Chapter_3_Form_Design/H%C3%ACnh%203.9.%20Giao%20di%E1%BB%87n%20%C4%91%C4%83ng%20k%C3%AD%20t%C3%A0i%20kho%E1%BA%A3n%20nh%C3%A2n%20vi%C3%AAn.png) |
| Nhập tên đăng nhập, mật khẩu; có tùy chọn hiển thị mật khẩu | Chọn nhân viên chưa có tài khoản; vai trò mặc định là Nhân viên |

### 3.2. Quản lý nhân viên

![Giao diện quản lý nhân viên](Documents/Diagrams/Chapter_3_Form_Design/H%C3%ACnh%203.11.%20Giao%20di%E1%BB%87n%20qu%E1%BA%A3n%20l%C3%BD%20nh%C3%A2n%20vi%C3%AAn.png)

*Chọn một dòng trong bảng để xem hồ sơ, cập nhật thông tin hoặc chuyển trạng thái làm việc.*

### 3.3. Quản lý sản phẩm

| Danh sách sản phẩm | Tìm kiếm sản phẩm |
|:---:|:---:|
| ![Danh sách sản phẩm](Documents/Diagrams/Chapter_3_Form_Design/Hinh_3.10_Giao_dien_Quan_ly_San_Pham.png) | ![Kết quả tìm kiếm sản phẩm](Documents/Screenshots/QuanLySanPham/05_TimKiemSanPham.png) |
| Mã sản phẩm kế tiếp được điền sẵn. Phiên bản hiện tại rút gọn bảng còn 4 cột ([xem ảnh](Documents/Screenshots/QuanLySanPham/01_GiaoDienDanhSach.png)) | Tìm theo mã `SP004` và trả về đúng một sản phẩm |

### 3.4. Bán hàng

![Giao diện thêm đơn hàng](Documents/Diagrams/Chapter_3_Form_Design/H%C3%ACnh%203.12.%20Giao%20di%E1%BB%87n%20th%C3%AAm%20%C4%91%C6%A1n%20h%C3%A0ng.png)

*Danh sách sản phẩm còn hàng ở bên trái, chi tiết đơn hàng ở bên phải; hệ thống thông báo sau khi tạo đơn và cập nhật tồn kho thành công.*

### 3.5. Nhập hàng

![Giao diện nhập hàng](Documents/Diagrams/Chapter_3_Form_Design/Hinh_3.13_Giao_dien_nhap_hang.png)

*Phần trên là thông tin phiếu nhập, phần giữa dùng để thêm từng sản phẩm, phần dưới hiển thị tổng tiền.*

### 3.6. Bản thiết kế Form trong Visual Studio

<details>
<summary>Nhấn để xem ảnh thiết kế của 6 Form</summary>

| Đăng nhập | Đăng kí tài khoản |
|:---:|:---:|
| ![Thiết kế Form đăng nhập](Documents/Diagrams/Chapter_3_Form_Design/H%C3%ACnh%203.2.%20Giao%20di%E1%BB%87n%20thi%E1%BA%BFt%20k%E1%BA%BF%20Form%20%C4%91%C4%83ng%20nh%E1%BA%ADp.png) | ![Thiết kế Form đăng kí tài khoản](Documents/Diagrams/Chapter_3_Form_Design/H%C3%ACnh%203.3.%20Giao%20di%E1%BB%87n%20thi%E1%BA%BFt%20k%E1%BA%BF%20Form%20%C4%91%C4%83ng%20k%C3%AD%20t%C3%A0i%20kho%E1%BA%A3n%20nh%C3%A2n%20vi%C3%AAn.png) |

| Quản lý sản phẩm | Quản lý nhân viên |
|:---:|:---:|
| ![Thiết kế Form quản lý sản phẩm](Documents/Diagrams/Chapter_3_Form_Design/Hinh_3.4_Thiet_ke_Form_San_Pham.png) | ![Thiết kế Form quản lý nhân viên](Documents/Diagrams/Chapter_3_Form_Design/H%C3%ACnh%203.5.%20Giao%20di%E1%BB%87n%20thi%E1%BA%BFt%20k%E1%BA%BF%20Form%20qu%E1%BA%A3n%20l%C3%BD%20nh%C3%A2n%20vi%C3%AAn.png) |

| Thêm đơn hàng | Nhập hàng |
|:---:|:---:|
| ![Thiết kế Form thêm đơn hàng](Documents/Diagrams/Chapter_3_Form_Design/H%C3%ACnh%203.6.%20Giao%20di%E1%BB%87n%20thi%E1%BA%BFt%20k%E1%BA%BF%20Form%20th%C3%AAm%20%C4%91%C6%A1n%20h%C3%A0ng.png) | ![Thiết kế Form nhập hàng](Documents/Diagrams/Chapter_3_Form_Design/Hinh_3.7_Thiet_ke_form_nhap_hang.png) |

</details>

---

## 4. Công nghệ sử dụng

| Thành phần | Công nghệ | Căn cứ trong repository |
|---|---|---|
| Ngôn ngữ | C# | Toàn bộ thư mục `Source` |
| Nền tảng | .NET 10 | `net10.0` (DTO, DAL, BUS) và `net10.0-windows` (GUI) |
| Giao diện | Windows Forms | `UseWindowsForms` trong project GUI |
| Cơ sở dữ liệu | Microsoft SQL Server LocalDB | Chuỗi kết nối tới `(localdb)\MSSQLLocalDB` |
| Truy cập dữ liệu | ADO.NET, gói `Microsoft.Data.SqlClient` 7.1.2 | Project DAL |
| Băm mật khẩu | `Rfc2898DeriveBytes` (PBKDF2) có sẵn trong .NET | `MatKhauHelper.cs` |
| Môi trường phát triển | Visual Studio, solution định dạng `.slnx` | `Source/GUI` |
| Quản lý mã nguồn | Git và GitHub | Repository này |

Dự án viết trực tiếp câu lệnh SQL bằng `SqlCommand`, `SqlDataAdapter` và `SqlDataReader`, không sử dụng ORM. Giá trị người dùng nhập được truyền qua tham số của câu lệnh để hạn chế lỗi SQL Injection.

---

## 5. Kiến trúc hệ thống

### 5.1. Mô hình 3-Tier

```mermaid
flowchart TB
    User([Người dùng]) --> GUI
    GUI["GUI<br/>Windows Forms"] --> BUS["BUS<br/>Kiểm tra và xử lý nghiệp vụ"]
    BUS --> DAL["DAL<br/>Truy vấn bằng ADO.NET"]
    DAL --> DB[(SQL Server LocalDB)]
    DTO["DTO<br/>Đối tượng truyền dữ liệu"]
    GUI -.-> DTO
    BUS -.-> DTO
    DAL -.-> DTO
```

| Tầng | Nhiệm vụ | Thành phần tiêu biểu |
|---|---|---|
| **GUI** – Graphical User Interface | Hiển thị dữ liệu, nhận thao tác, kiểm tra nhập liệu cơ bản, thông báo kết quả | `FrmLogin`, `FrmSanPham`, `FrmThemDonHang` |
| **BUS** – Business Logic Layer | Kiểm tra quy tắc nghiệp vụ, phân quyền, chuẩn hóa dữ liệu, băm mật khẩu | `SanPhamBUS`, `NhanVienBUS`, `PhienDangNhap` |
| **DAL** – Data Access Layer | Mở kết nối, thực thi SQL, quản lý transaction | `DbConnectionFactory`, `HoaDonNhapDAL` |
| **DTO** – Data Transfer Object | Mang dữ liệu giữa các tầng, không chứa xử lý nghiệp vụ | `SanPhamDTO`, `DonHangDTO` |

Project GUI chỉ tham chiếu BUS và DTO, không tham chiếu trực tiếp DAL. Nhờ đó giao diện không chứa câu lệnh SQL, và thay đổi ở tầng dữ liệu ít ảnh hưởng đến các Form.

### 5.2. Luồng xử lý khi tạo đơn hàng

```mermaid
sequenceDiagram
    actor ND as Người dùng
    participant G as FrmThemDonHang
    participant B as DonHangBUS
    participant D as DonHangDAL
    participant S as SQL Server
    ND->>G: Chọn sản phẩm, nhấn Tạo đơn hàng
    G->>B: TaoDonHang(DonHangDTO, danh sách chi tiết)
    B->>B: Kiểm tra đơn có ít nhất một sản phẩm
    B->>D: LuuDonHang(...)
    D->>S: Bắt đầu transaction
    D->>S: Thêm DonHang
    loop Mỗi sản phẩm
        D->>S: Thêm ChiTietDonHang
        D->>S: Trừ SoLuongTon nếu còn đủ hàng
    end
    alt Tất cả thành công
        D->>S: Commit
        G-->>ND: Thông báo tạo đơn thành công
    else Thiếu hàng hoặc có lỗi
        D->>S: Rollback
        G-->>ND: Thông báo lỗi
    end
```

### 5.3. Tài liệu phân tích UML

![Biểu đồ Use Case tổng quát](Documents/Diagrams/Chapter_2_UML/Bi%E1%BB%83u%20%C4%91%E1%BB%93%20Use%20Case%20t%E1%BB%95ng%20qu%C3%A1t%20c%E1%BB%A7a%20h%E1%BB%87%20th%E1%BB%91ng.png)

*Biểu đồ Use Case tổng quát của hệ thống ở giai đoạn phân tích.*

Các biểu đồ UML thể hiện **thiết kế ban đầu**. Một số use case như thống kê, báo cáo, quản lý khách hàng, quản lý nhà cung cấp và các lớp tìm kiếm riêng (`frmTimKiem`, `TimKiemBUS`, `TimKiemDAL`) chưa có trong mã nguồn; chức năng tìm kiếm hiện nằm trong từng Form.

| Chức năng | Hoạt động | Trạng thái | Cộng tác | Tuần tự |
|---|:---:|:---:|:---:|:---:|
| Đăng nhập | [Hình 2.2](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.2.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20ho%E1%BA%A1t%20%C4%91%E1%BB%99ng%20ch%E1%BB%A9c%20n%C4%83ng%20%C4%91%C4%83ng%20nh%E1%BA%ADp.png) | [Hình 2.3](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.3.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20tr%E1%BA%A1ng%20th%C3%A1i%20ch%E1%BB%A9c%20n%C4%83ng%20%C4%91%C4%83ng%20nh%E1%BA%ADp.png) | [Hình 2.4](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.4.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20c%E1%BB%99ng%20t%C3%A1c%20ch%E1%BB%A9c%20n%C4%83ng%20%C4%91%C4%83ng%20nh%E1%BA%ADp.png) | [Hình 2.5](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.5.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20tr%C3%ACnh%20t%E1%BB%B1%20ch%E1%BB%A9c%20n%C4%83ng%20%C4%91%C4%83ng%20nh%E1%BA%ADp.png) |
| Đăng ký tài khoản | [Hình 2.6](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.6.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20ho%E1%BA%A1t%20%C4%91%E1%BB%99ng%20ch%E1%BB%A9c%20n%C4%83ng%20%C4%91%C4%83ng%20k%C3%BD%20t%C3%A0i%20kho%E1%BA%A3n%20nh%C3%A2n%20vi%C3%AAn.png) | [Hình 2.7](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.7.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20tr%E1%BA%A1ng%20th%C3%A1i%20ch%E1%BB%A9c%20n%C4%83ng%20%C4%91%C4%83ng%20k%C3%BD%20t%C3%A0i%20kho%E1%BA%A3n%20nh%C3%A2n%20vi%C3%AAn.png) | [Hình 2.8](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.8.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20c%E1%BB%99ng%20t%C3%A1c%20ch%E1%BB%A9c%20n%C4%83ng%20%C4%91%C4%83ng%20k%C3%BD%20t%C3%A0i%20kho%E1%BA%A3n%20nh%C3%A2n%20vi%C3%AAn.png) | [Hình 2.9](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.9.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20tu%E1%BA%A7n%20t%E1%BB%B1%20ch%E1%BB%A9c%20n%C4%83ng%20%C4%91%C4%83ng%20k%C3%BD%20t%C3%A0i%20kho%E1%BA%A3n%20nh%C3%A2n%20vi%C3%AAn.png) |
| Quản lý | [Hình 2.10](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.10_Bi%E1%BB%83u%20%C4%91%E1%BB%93%20ho%E1%BA%A1t%20%C4%91%E1%BB%99ng%20ch%E1%BB%A9c%20n%C4%83ng%20qu%E1%BA%A3n%20l%C3%BD.png) | [Hình 2.11](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.11.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20tr%E1%BA%A1ng%20th%C3%A1i%20ch%E1%BB%A9c%20n%C4%83ng%20qu%E1%BA%A3n%20l%C3%BD.png) | [Hình 2.12](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.12.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20c%E1%BB%99ng%20t%C3%A1c%20ch%E1%BB%A9c%20n%C4%83ng%20qu%E1%BA%A3n%20l%C3%BD.png) | [Hình 2.13](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.13.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20tu%E1%BA%A7n%20t%E1%BB%B1%20ch%E1%BB%A9c%20n%C4%83ng%20qu%E1%BA%A3n%20l%C3%BD.png) |
| Tìm kiếm | [Hình 2.14](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.14.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20ho%E1%BA%A1t%20%C4%91%E1%BB%99ng%20ch%E1%BB%A9c%20n%C4%83ng%20t%C3%ACm%20ki%E1%BA%BFm.png) | [Hình 2.15](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.15.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20tr%E1%BA%A1ng%20th%C3%A1i%20ch%E1%BB%A9c%20n%C4%83ng%20t%C3%ACm%20ki%E1%BA%BFm.png) | [Hình 2.16](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.16.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20c%E1%BB%99ng%20t%C3%A1c%20ch%E1%BB%A9c%20n%C4%83ng%20t%C3%ACm%20ki%E1%BA%BFm.png) | [Hình 2.17](Documents/Diagrams/Chapter_2_UML/H%C3%ACnh%202.17.%20Bi%E1%BB%83u%20%C4%91%E1%BB%93%20tu%E1%BA%A7n%20t%E1%BB%B1%20ch%E1%BB%A9c%20n%C4%83ng%20t%C3%ACm%20ki%E1%BA%BFm.png) |

---

## 6. Cơ sở dữ liệu

Hệ thống sử dụng **Microsoft SQL Server** với cơ sở dữ liệu `QuanLyCuaHangThietBiCongNghe`, gồm 9 bảng, 9 khóa ngoại, 2 ràng buộc `UNIQUE` và 13 ràng buộc `CHECK`.

### 6.1. Sơ đồ ERD

![Sơ đồ ERD của cơ sở dữ liệu](Documents/Diagrams/Chapter_3_ERD/Hinh_3.1_ERD.png)

### 6.2. Danh sách bảng

| STT | Bảng | Khóa chính | Chức năng |
|:---:|---|---|---|
| 1 | `SanPham` | `MaSanPham` | Thông tin sản phẩm, giá bán, số lượng tồn và trạng thái kinh doanh |
| 2 | `KhachHang` | `MaKhachHang` | Họ tên và thông tin liên hệ của khách hàng |
| 3 | `NhaCungCap` | `MaNhaCungCap` | Thông tin nhà cung cấp và trạng thái hợp tác |
| 4 | `NhanVien` | `MaNhanVien` | Hồ sơ và trạng thái làm việc của nhân viên |
| 5 | `TaiKhoan` | `MaTaiKhoan` | Tên đăng nhập, mật khẩu đã băm và vai trò |
| 6 | `DonHang` | `MaDonHang` | Thông tin chung của đơn bán hàng |
| 7 | `ChiTietDonHang` | `MaDonHang`, `MaSanPham` | Sản phẩm, số lượng và đơn giá trong từng đơn |
| 8 | `HoaDonNhapHang` | `MaHoaDonNhap` | Thông tin chung của phiếu nhập |
| 9 | `ChiTietHoaDonNhap` | `MaHoaDonNhap`, `MaSanPham` | Sản phẩm, số lượng và giá nhập trong từng phiếu |

### 6.3. Các mối quan hệ

| Bảng chứa khóa ngoại | Tham chiếu tới | Ý nghĩa |
|---|---|---|
| `TaiKhoan` | `NhanVien` | Mỗi nhân viên có tối đa một tài khoản (kết hợp `UNIQUE`) |
| `DonHang` | `KhachHang` | Khách hàng của đơn; cho phép `NULL` với khách mua trực tiếp |
| `DonHang` | `NhanVien` | Nhân viên lập đơn |
| `ChiTietDonHang` | `DonHang`, `SanPham` | Quan hệ nhiều – nhiều giữa đơn hàng và sản phẩm |
| `HoaDonNhapHang` | `NhaCungCap`, `NhanVien` | Nguồn hàng và nhân viên lập phiếu |
| `ChiTietHoaDonNhap` | `HoaDonNhapHang`, `SanPham` | Quan hệ nhiều – nhiều giữa phiếu nhập và sản phẩm |

### 6.4. Quy tắc toàn vẹn dữ liệu

- Giá bán, giá nhập, tổng tiền và tồn kho không được âm; số lượng trong chi tiết phải lớn hơn 0.
- `ThanhTien` phải đúng bằng số lượng nhân đơn giá.
- `VaiTro` chỉ nhận `Manager` hoặc `Employee`; trạng thái giao dịch chỉ nhận `Completed` hoặc `Cancelled`.
- Không dùng `ON DELETE CASCADE` để bảo vệ lịch sử giao dịch.

---

## 7. Cấu trúc thư mục dự án

```text
quanlycuahangthietbicongnghe/
├── Database/
│   ├── 01_CreateDatabase.sql
│   ├── 02_CreateTables.sql
│   ├── 03_CreateConstraints.sql
│   ├── 04_InsertNhanVienNhom.sql
│   └── 05_InsertTaiKhoanMau.sql
├── Documents/
│   ├── Diagrams/
│   │   ├── Chapter_2_UML/
│   │   ├── Chapter_3_ERD/
│   │   ├── Chapter_3_Form_Design/
│   │   └── README.md
│   └── Screenshots/
│       ├── QuanLySanPham/
│       └── README.md
├── Source/
│   ├── DTO/
│   │   ├── ChiTietDonHangDTO.cs
│   │   ├── ChiTietHoaDonNhapDTO.cs
│   │   ├── DonHangDTO.cs
│   │   ├── HoaDonNhapDTO.cs
│   │   ├── NhanVienDTO.cs
│   │   ├── SanPhamDTO.cs
│   │   ├── TaiKhoanDTO.cs
│   │   └── QuanLyCuaHangThietBiCongNghe.DTO.csproj
│   ├── DAL/
│   │   ├── DbConnectionFactory.cs
│   │   ├── DonHangDAL.cs
│   │   ├── HoaDonNhapDAL.cs
│   │   ├── NhaCungCapDAL.cs
│   │   ├── NhanVienDAL.cs
│   │   ├── SanPhamDAL.cs
│   │   ├── TaiKhoanDAL.cs
│   │   └── QuanLyCuaHangThietBiCongNghe.DAL.csproj
│   ├── BUS/
│   │   ├── DonHangBUS.cs
│   │   ├── HoaDonNhapBUS.cs
│   │   ├── MatKhauHelper.cs
│   │   ├── NhaCungCapBUS.cs
│   │   ├── NhanVienBUS.cs
│   │   ├── PhienDangNhap.cs
│   │   ├── SanPhamBUS.cs
│   │   ├── TaiKhoanBUS.cs
│   │   └── QuanLyCuaHangThietBiCongNghe.BUS.csproj
│   └── GUI/
│       ├── Forms/
│       │   ├── FrmLogin.cs
│       │   ├── FrmMain.cs
│       │   ├── FrmNhanVien.cs
│       │   ├── FrmNhapHang.cs
│       │   ├── FrmRegister.cs
│       │   ├── FrmSanPham.cs
│       │   └── FrmThemDonHang.cs
│       ├── Program.cs
│       ├── QuanLyCuaHangThietBiCongNghe.GUI.csproj
│       └── QuanLyCuaHangThietBiCongNghe.slnx
└── README.md
```

Cây thư mục lược bớt các tệp `.Designer.cs`, `.resx`, `.gitkeep`, các tệp ảnh và README con của từng tầng.

| Thư mục | Vai trò |
|---|---|
| [`Database`](Database) | Tập lệnh SQL tạo cơ sở dữ liệu, bảng, ràng buộc và dữ liệu nhân viên, tài khoản mẫu |
| [`Documents/Diagrams`](Documents/Diagrams) | Biểu đồ UML, sơ đồ ERD, ảnh thiết kế và ảnh giao diện |
| [`Documents/Screenshots`](Documents/Screenshots) | Ảnh minh chứng kiểm thử chức năng quản lý sản phẩm |
| [`Source/DTO`](Source/DTO) | Các lớp đối tượng truyền dữ liệu |
| [`Source/DAL`](Source/DAL) | Kết nối và truy vấn cơ sở dữ liệu |
| [`Source/BUS`](Source/BUS) | Xử lý nghiệp vụ, phiên đăng nhập và băm mật khẩu |
| [`Source/GUI`](Source/GUI) | Giao diện Windows Forms, điểm khởi chạy và tệp solution |

---

## 8. Hướng dẫn cài đặt và chạy chương trình

### 8.1. Yêu cầu môi trường

- Máy tính Windows đáp ứng yêu cầu của Visual Studio 2026.
- Visual Studio 2026 (phiên bản 18.0 trở lên) với workload **.NET desktop development**. Visual Studio 2022 không hỗ trợ chính thức việc build project `net10.0`.
- .NET 10 SDK (đi kèm Visual Studio 2026).
- SQL Server Express LocalDB, instance `MSSQLLocalDB`.
- SQL Server Management Studio (SSMS) hoặc SQL Server Object Explorer trong Visual Studio để chạy các tập lệnh SQL.
- Git.

### 8.2. Clone repository

```bash
git clone https://github.com/lamkhuengo13-afk/quanlycuahangthietbicongnghe.git
cd quanlycuahangthietbicongnghe
```

### 8.3. Khởi tạo cơ sở dữ liệu

Khởi động LocalDB:

```bash
sqllocaldb start MSSQLLocalDB
```

Trong SSMS, kết nối tới server `(localdb)\MSSQLLocalDB` bằng Windows Authentication, sau đó chạy các tệp trong thư mục `Database` **theo đúng thứ tự**:

| Thứ tự | Tập lệnh | Tác dụng |
|:---:|---|---|
| 1 | [`01_CreateDatabase.sql`](Database/01_CreateDatabase.sql) | Tạo cơ sở dữ liệu nếu chưa tồn tại |
| 2 | [`02_CreateTables.sql`](Database/02_CreateTables.sql) | Tạo 9 bảng |
| 3 | [`03_CreateConstraints.sql`](Database/03_CreateConstraints.sql) | Tạo khóa ngoại, `UNIQUE` và `CHECK` |
| 4 | [`04_InsertNhanVienNhom.sql`](Database/04_InsertNhanVienNhom.sql) | Thêm 3 nhân viên `NV004`, `NV005`, `NV006` |
| 5 | [`05_InsertTaiKhoanMau.sql`](Database/05_InsertTaiKhoanMau.sql) | Thêm 3 tài khoản mẫu cho các nhân viên trên |

> [!NOTE]
> Repository chưa có tập lệnh dữ liệu mẫu cho sản phẩm, khách hàng và nhà cung cấp. Trên cơ sở dữ liệu mới tạo, danh sách sản phẩm khi lập đơn hàng sẽ trống. Sản phẩm có thể thêm bằng `FrmSanPham`; nhà cung cấp và khách hàng cần thêm trực tiếp trong SQL Server.

### 8.4. Kiểm tra chuỗi kết nối

Chuỗi kết nối nằm trong [`Source/DAL/DbConnectionFactory.cs`](Source/DAL/DbConnectionFactory.cs):

```csharp
@"Server=(localdb)\MSSQLLocalDB;Database=QuanLyCuaHangThietBiCongNghe;Integrated Security=True;TrustServerCertificate=True;"
```

Nếu dùng LocalDB mặc định thì không cần thay đổi. Nếu dùng instance khác, sửa giá trị `Server` cho phù hợp.

### 8.5. Build và chạy ứng dụng

1. Mở tệp `Source/GUI/QuanLyCuaHangThietBiCongNghe.slnx` bằng Visual Studio.
2. Chờ Visual Studio khôi phục gói NuGet `Microsoft.Data.SqlClient`.
3. Nhấn chuột phải vào project `QuanLyCuaHangThietBiCongNghe.GUI`, chọn **Set as Startup Project**.
4. Chọn **Build > Build Solution** (`Ctrl + Shift + B`).
5. Nhấn `F5` để chạy. Màn hình đăng nhập sẽ xuất hiện đầu tiên.

### 8.6. Đăng nhập

Tập lệnh `05_InsertTaiKhoanMau.sql` tạo sẵn các tài khoản:

| Tên đăng nhập | Mã nhân viên | Vai trò |
|---|---|---|
| `khuenv` | `NV004` | Manager |
| `dongtn` | `NV005` | Employee |
| `linhnh` | `NV006` | Employee |

Repository chỉ lưu **mật khẩu đã băm**, không công bố mật khẩu gốc. Vui lòng liên hệ nhóm thực hiện để nhận mật khẩu dùng thử.

Để cấp tài khoản mới: đăng nhập bằng tài khoản Manager, đóng cửa sổ đơn hàng để quay lại màn hình đăng nhập, rồi chọn liên kết **Đăng ký ngay**.

### 8.7. Mở các chức năng còn lại

Để chạy thử trang tổng quan cùng các Form nhân viên, sản phẩm và nhập hàng, sửa dòng mở Form sau khi đăng nhập trong [`Source/GUI/Forms/FrmLogin.cs`](Source/GUI/Forms/FrmLogin.cs):

```csharp
// Hiện tại
FrmThemDonHang frm = new FrmThemDonHang(tk);

// Thay bằng
FrmMain frm = new FrmMain(tk);
```

---

## 9. Kiểm thử và kết quả

### 9.1. Minh chứng kiểm thử

Nhóm kiểm thử thủ công trên giao diện. Repository chưa có project kiểm thử tự động.

| Chức năng | Nội dung kiểm thử | Kết quả ghi nhận trong ảnh |
|---|---|---|
| Thêm sản phẩm | Nhập `SP009` – Laptop HP Victus 15 | Thông báo "Thêm sản phẩm thành công." |
| Kiểm tra dữ liệu | Nhập giá bán bằng 0 | Cảnh báo "Giá bán phải lớn hơn 0." |
| Cập nhật sản phẩm | Đổi tên `SP004` | Thông báo "Cập nhật sản phẩm thành công." |
| Tìm kiếm sản phẩm | Tìm từ khóa `SP004` | Hiển thị đúng sản phẩm với tên đã sửa ([ảnh](Documents/Screenshots/QuanLySanPham/05_TimKiemSanPham.png)) |
| Ngừng kinh doanh | Chọn `SP009` | Thông báo "Đã ngừng kinh doanh sản phẩm." |
| Tạo đơn hàng | Đơn `DH001` gồm 2 sản phẩm, tổng 18.190.000 VNĐ | Thông báo tạo đơn và cập nhật tồn kho thành công ([ảnh](Documents/Diagrams/Chapter_3_Form_Design/H%C3%ACnh%203.12.%20Giao%20di%E1%BB%87n%20th%C3%AAm%20%C4%91%C6%A1n%20h%C3%A0ng.png)) |

| Thêm sản phẩm | Kiểm tra dữ liệu đầu vào |
|:---:|:---:|
| ![Thêm sản phẩm thành công](Documents/Screenshots/QuanLySanPham/02_ThemSanPham.png) | ![Cảnh báo giá bán không hợp lệ](Documents/Screenshots/QuanLySanPham/03_KiemTraDuLieu.png) |

| Cập nhật sản phẩm | Ngừng kinh doanh sản phẩm |
|:---:|:---:|
| ![Cập nhật sản phẩm thành công](Documents/Screenshots/QuanLySanPham/04_SuaSanPham.png) | ![Ngừng kinh doanh sản phẩm thành công](Documents/Screenshots/QuanLySanPham/06_NgungKinhDoanh.png) |

Các chức năng đăng nhập, cấp tài khoản, quản lý nhân viên và nhập hàng đã có ảnh giao diện tại [mục 3](#3-hình-ảnh-giao-diện-phần-mềm), nhưng repository chưa có ảnh ghi lại kết quả kiểm thử.

### 9.2. Kết quả đạt được

- Hoàn thành cơ sở dữ liệu 9 bảng với đầy đủ khóa và ràng buộc toàn vẹn.
- Tổ chức mã nguồn thành 4 project riêng biệt theo kiến trúc 3-Tier.
- Xây dựng 7 Form cùng các lớp xử lý cho những nghiệp vụ chính.
- Áp dụng transaction cho nhập hàng và bán hàng, băm mật khẩu và phân quyền theo vai trò.

### 9.3. Giới hạn hiện tại

- `FrmMain` chưa được nối vào luồng đăng nhập (xem [mục 8.7](#87-mở-các-chức-năng-còn-lại)).
- Đóng cửa sổ đơn hàng chưa kết thúc phiên đăng nhập; chức năng đăng xuất chỉ có trong `FrmMain`.
- `FrmRegister` chỉ mở được từ màn hình đăng nhập, trong khi lại yêu cầu phiên của Người quản lý còn hiệu lực.
- Chưa có giao diện quản lý khách hàng, nhà cung cấp và chưa xem lại hoặc hủy được đơn hàng, phiếu nhập đã lưu.
- Mã đơn hàng được sinh theo số lượng đơn hiện có nên có thể trùng khi nhiều người lập đơn cùng lúc.
- Nút "Hủy" trên Form nhập hàng chưa được gắn xử lý.
- Danh mục loại sản phẩm và đơn vị tính đang khai báo cố định trong mã nguồn.
- Chuỗi kết nối được viết trực tiếp trong mã nguồn, chưa tách ra tệp cấu hình.

---

## 10. Thành viên thực hiện

| STT | Họ và tên |
|:---:|---|
| 1 | Ngô Lam Khuê |
| 2 | Nguyễn Thị Hồng Linh |
| 3 | Trần Nhật Đông |

---

## 11. Định hướng phát triển

Các nội dung dưới đây là **dự kiến**, chưa có trong phiên bản hiện tại.

**Hoàn thiện phiên bản hiện tại**

- Mở trang tổng quan sau khi đăng nhập và đưa chức năng cấp tài khoản vào trang này.
- Bổ sung tập lệnh dữ liệu mẫu cho sản phẩm, khách hàng và nhà cung cấp.
- Sinh mã đơn hàng bên trong transaction, tương tự cách đang áp dụng cho phiếu nhập.

**Mở rộng nghiệp vụ**

- Quản lý khách hàng và nhà cung cấp.
- Xem lịch sử, chi tiết và hủy đơn hàng hoặc phiếu nhập kèm hoàn lại tồn kho.
- Thống kê doanh thu, sản phẩm bán chạy và cảnh báo sắp hết hàng.
- In hóa đơn và xuất báo cáo ra Excel hoặc PDF.
- Đổi mật khẩu, đặt lại mật khẩu và khóa, mở khóa tài khoản.

**Nâng cao kỹ thuật**

- Chuyển chuỗi kết nối sang tệp cấu hình.
- Xây dựng kiểm thử tự động cho tầng BUS.
- Ghi nhật ký thao tác của người dùng và hỗ trợ sao lưu dữ liệu.
