using System;

namespace PersonalLibraryManager.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? ISBN { get; set; }
    public DateTime? PublicationDate { get; set; }
    public int? Rating { get; set; } // 1~5
    public string? Memo { get; set; }
    public string? CoverImagePath { get; set; }
    public ReadingStatus ReadingStatus { get; set; } = ReadingStatus.Unread;

    // 카카오 API에서 가져오는 추가 정보
    public string? Description { get; set; }  // 도서 소개
    public int? Price { get; set; }           // 정가
    public int? SalePrice { get; set; }       // 판매가
    public string? BookUrl { get; set; }      // 상품 URL (카카오/다음 책 페이지)
    public string? Translator { get; set; }   // 번역자
    public string? Status { get; set; }       // 판매 상태 (정상, 품절, 절판 등)

    // Foreign Keys
    public int CategoryId { get; set; }
    public int? PublisherId { get; set; }

    // Navigation Properties
    public virtual Category Category { get; set; } = null!;
    public virtual Publisher? Publisher { get; set; }
}
