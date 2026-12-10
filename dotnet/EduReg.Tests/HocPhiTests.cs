using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests;

[TestFixture]
public class HocPhiTests
{
    // Kết quả mong đợi tính tay theo R06: tín chỉ × 500.000 [× 1,2 nếu thực hành] rồi áp diện.
    [TestCase(1, false, 'N', 500_000, TestName = "HP01_1TC_khongTH_dienN")]
    [TestCase(3, false, 'N', 1_500_000, TestName = "HP02_3TC_khongTH_dienN")]
    [TestCase(3, true, 'N', 1_800_000, TestName = "HP03_3TC_coTH_dienN")]
    [TestCase(3, false, 'A', 0, TestName = "HP04_3TC_dienA_mienHoc")]
    [TestCase(3, true, 'A', 0, TestName = "HP05_3TC_coTH_dienA")]
    [TestCase(3, false, 'B', 750_000, TestName = "HP06_3TC_dienB")]
    [TestCase(3, true, 'B', 900_000, TestName = "HP07_3TC_coTH_dienB")]
    [TestCase(3, false, 'C', 1_050_000, TestName = "HP08_3TC_dienC")]
    [TestCase(3, true, 'C', 1_260_000, TestName = "HP09_3TC_coTH_dienC")]
    public void TinhHocPhi_HopLe(int soTinChi, bool thucHanh, char dien, decimal mongDoi)
    {
        // Act
        decimal thucTe = HocPhi.TinhHocPhi(soTinChi, thucHanh, dien);

        // Assert
        Assert.That(thucTe, Is.EqualTo(mongDoi));
    }

    [Test]
    public void HP10_SoTinChiKhongDuong_NemNgoaiLe()
    {
        Assert.Throws<ArgumentException>(() => HocPhi.TinhHocPhi(0, false, 'N'));
    }
}
