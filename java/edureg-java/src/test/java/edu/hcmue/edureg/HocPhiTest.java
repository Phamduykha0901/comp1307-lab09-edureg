package edu.hcmue.edureg;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

class HocPhiTest {

    // Sai số cho phép khi so sánh số thực (double), vì phép nhân 1.2 có thể lệch rất nhỏ
    private static final double SAI_SO = 0.01;

    // S1: số tín chỉ <= 0 thì hàm phải ném IllegalArgumentException
    @Test
    void s1_soTinChiKhongDuong() {
        assertThrows(IllegalArgumentException.class,
                () -> HocPhi.tinhHocPhi(0, false, 'N'));
    }

    // S2: diện A được miễn toàn bộ học phí nên kết quả là 0
    @Test
    void s2_dienA() {
        assertEquals(0.0, HocPhi.tinhHocPhi(3, true, 'A'), SAI_SO);
    }

    // S3: 3 tín chỉ, có thực hành (nhân 1.2), diện B (giảm 50%) → 900.000
    @Test
    void s3_dienB_thucHanh() {
        assertEquals(900_000.0, HocPhi.tinhHocPhi(3, true, 'B'), SAI_SO);
    }
}