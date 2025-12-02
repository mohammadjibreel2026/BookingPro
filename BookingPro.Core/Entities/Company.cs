
namespace BookingPro.Core.Entities;

public class Company
{
    public int Id { get; set; } // رقم الشركة (المفتاح الأساسي)
    public string Name { get; set; } // اسم الشركة
    public string Description { get; set; } // وصف الشركة
    public string Phone { get; set; } // رقم التواصل
    public string Address { get; set; } // العنوان

}
