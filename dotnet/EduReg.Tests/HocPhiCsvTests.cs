using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests;

[TestFixture]
public class HocPhiCsvTests
{
    // Đọc 20 bộ dữ liệu từ hoc-phi.csv (copy ra thư mục chạy nhờ CopyToOutputDirectory trong .csproj)
    public static IEnumerable<TestCaseData> DuLieu()
    {
        string duongDan = Path.Combine(TestContext.CurrentContext.TestDirectory, "hoc-phi.csv");
        foreach (string dong in File.ReadLines(duongDan).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(dong)) continue;
            string[] c = dong.Split(',');
            int tinChi = int.Parse(c[0]);
            bool thucHanh = bool.Parse(c[1]);
            char dien = c[2][0];
            decimal mongDoi = decimal.Parse(c[3], System.Globalization.CultureInfo.InvariantCulture);
            yield return new TestCaseData(tinChi, thucHanh, dien, mongDoi)
                .SetName($"CSV_{tinChi}TC_TH{thucHanh}_Dien{dien}");
        }
    }

    [TestCaseSource(nameof(DuLieu))]
    public void TinhHocPhi_TheoTepCsv(int soTinChi, bool thucHanh, char dien, decimal mongDoi)
    {
        Assert.That(HocPhi.TinhHocPhi(soTinChi, thucHanh, dien), Is.EqualTo(mongDoi));
    }
}
