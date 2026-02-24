# stella-kebab-mvc
# GreenEye - Entity-Relationship Diagram (ERD)

This document contains the Entity-Relationship Diagram for the GreenEye Platform, representing the database schema based on the Clean Architecture Domain Entities.

## Domain Bounded Contexts
1. **Authentication & Identity**: User, TempUser, OTP, RefreshToken
2. **Community & Social**: Post, Category, Comment, Like, Favorite, Images
3. **Marketplace & E-Commerce**: Product, Category, Order, Cart, Payment, Shipment, Wallet, Review
4. **AI & Environmental**: CropDisease, CropRecommendationResult, DesertificationForecast

## ERD Diagram

```mermaid
erDiagram
    %% ==========================================
    %% 1. Authentication & Identity
    %% ==========================================
    USER ||--o{ POST : "creates"
    USER ||--o{ COMMENT : "writes"
    USER ||--o{ LIKE : "gives"
    USER ||--o{ FAVORITE : "adds"
    USER ||--o{ ORDER : "places"
    USER ||--o{ REVIEW : "writes"
    USER ||--o{ CART : "owns"
    USER ||--o| WALLET : "has"
    USER ||--o{ CROP_DISEASE : "detects"
    USER ||--o{ CROP_RECOMMENDATION : "requests"
    USER ||--o{ FORECAST : "views"
    USER ||--o{ REFRESH_TOKEN : "has"
    USER ||--o{ OTP : "receives"
    USER ||--o{ NOTIFICATION : "receives"
    USER ||--o{ PRODUCT : "sells (vendor)"

    TEMP_USER {
        string Email
        string VerificationCode
        datetime ExpiresAt
    }

    %% ==========================================
    %% 2. Community & Social Space
    %% ==========================================
    COMMUNITY_CATEGORY ||--o{ POST_CATEGORY : "contains"
    POST ||--o{ POST_CATEGORY : "belongs to"
    POST ||--o{ POST_IMAGE : "has"
    POST ||--o{ COMMENT : "has"
    POST ||--o{ LIKE : "receives"
    POST ||--o{ FAVORITE : "bookmarked as"

    COMMENT ||--o{ COMMENT_IMAGE : "has"

    %% ==========================================
    %% 3. Marketplace & E-Commerce
    %% ==========================================
    MARKET_CATEGORY ||--o{ PRODUCT : "categorizes"
    
    PRODUCT ||--o{ PRODUCT_IMAGE : "has"
    PRODUCT ||--o{ REVIEW : "receives"
    PRODUCT ||--o{ CART_ITEM : "added as"
    PRODUCT ||--o{ ORDER_ITEM : "ordered as"

    CART ||--o{ CART_ITEM : "contains"

    ORDER ||--o{ ORDER_ITEM : "contains"
    ORDER ||--|| PAYMENT : "paid via"
    ORDER ||--|| SHIPMENT_INFO : "shipped to"

    %% Wallet System
    WALLET ||--o{ WALLET_TRANSACTION : "records"
    WALLET ||--o{ WITHDRAWAL_REQUEST : "requests"

    %% ==========================================
    %% 4. AI & Environmental Services
    %% ==========================================
    CROP_DISEASE {
        string ImageUrl
        string DiseaseName
        float Confidence
        datetime CreatedAt
    }

    CROP_RECOMMENDATION {
        string RecommendedCrop
        float Latitude
        float Longitude
        string LocationName
        string EnvironmentalFactors
        datetime CreatedAt
    }

    FORECAST {
        float Latitude
        float Longitude
        string DesertificationLevel
        string Trend
        datetime CreatedAt
    }
```
