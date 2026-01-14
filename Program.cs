//void itu aksi, sementara non void itu aksi sekaligus mengeluarkan value, jadi misal void itu bos, nah dia itu kerja tapi tidak akan mengeluarkan
//sesuatu yang bisa dimanfaatkan, kalau non void itu kerja lalu akan menghasilkan sesuatu yang bisa dimanfaatkan kembali

static void tambah (int a, int b) // ini () parameter aka apa yang mau di tampung
{
    int c = 0;
    c = a + b;
    Console.WriteLine($"{a} + {b} = {c}");
}
static void kurang(int a, int b)
{
    int c = 0;
    c = a - b;
    Console.WriteLine($"{a} / {b} = {c}");
}
static void kali(int a, int b)
{
    int c = 0;
    c = a * b;
    Console.WriteLine($"{a} x {b} = {c}");
}
static void bagi(int a, int b)
{
    int c = 0;
    c = a / b;
    Console.WriteLine($"{a} + {b} = {c}");
}

tambah(10, 2); // ini argumen,yang kita kirim ke argumen)
tambah(5, 3);
tambah(6, 4);
kurang(10, 5);
kali(10, 6);
kali(10, 7);
bagi(10, 2);