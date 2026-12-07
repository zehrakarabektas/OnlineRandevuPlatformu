using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuUI.Dto.PaginationDto
{
    public class PageResultDto<T>
    {
        public List<T> items{get;set;}=new List<T>();
        public int totalItems{get;set;}
        public int pageSize{get;set;}
        public int pageNumber{get;set;}
        
    }
}