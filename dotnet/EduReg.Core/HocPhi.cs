namespace EduReg.Core;

/// <summary>
/// R06 – Tính học phí (bản dựng lại, vì gói gốc không có):
///  - Đơn giá 500.000 đ / tín chỉ.
///  - Học phần có thực hành: nhân 1,2.
///  - Diện A: miễn 100%; diện B: giảm 50% (nhân 0,5); diện C: giảm 30% (nhân 0,7); diện N: bình thường.
///  - Số tín chỉ phải dương; diện ngoài N/A/B/C là không hợp lệ.
/// </summary>
public static class HocPhi
{
    public const decimal DonGia = 500_000m;

    public static decimal TinhHocPhi(int soTinChi, bool thucHanh, char dien)
    {
        if (soTinChi <= 0)
            throw new ArgumentException("Số tín chỉ phải dương", nameof(soTinChi));
        if (dien != 'N' && dien != 'A' && dien != 'B' && dien != 'C')
            throw new ArgumentException("Diện không hợp lệ", nameof(dien));

        decimal hocPhi = soTinChi * DonGia;
        if (thucHanh)
            hocPhi *= 1.2m;

        if (dien == 'A')
            hocPhi = 0m;
        else if (dien == 'B')
            hocPhi *= 0.5m;
        else if (dien == 'C')
            hocPhi *= 0.7m;

        return hocPhi;
    }
}
