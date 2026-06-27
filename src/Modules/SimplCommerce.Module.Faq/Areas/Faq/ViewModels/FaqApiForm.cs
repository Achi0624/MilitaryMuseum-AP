using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Faq.Areas.Faq.ViewModels
{
    public class FaqApiForm
    {
       public List<FaqITemDetail> faqITemDetails { get; set; } 

        public List<FaqCategoryDetail> faqCategoryDetails { get; set; } 

        public class FaqITemDetail
        {
            public long id { get; set; }

            public string name { get; set; }

            public string content { get; set; }

            public long categoryId { get; set; }

            public int sort { get; set; }
        }

        public class FaqCategoryDetail
        {
            public long id { get; set; }

            public string name { get; set; }
            
            public int sort { get; set; }   
        }
    }
}
