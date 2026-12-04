# BookGraphql

May chu GraphQL rut gon va may khach `HttpClient` cho du lieu sach trong bo nho. Khong can goi NuGet GraphQL; parser regex chi du de minh hoa cach chon truong, kiem tra schema rut gon, phan giai va tra `data`/`errors`.

## Chay

Can .NET 10 SDK. Tu thu muc `BookGraphql`:

```powershell
dotnet build src/BookGraphql.Api/BookGraphql.Api.csproj
dotnet build src/BookGraphql.Client/BookGraphql.Client.csproj
dotnet run --project src/BookGraphql.Api
```

Mo terminal thu hai va chay:

```powershell
dotnet run --project src/BookGraphql.Client
```

May chu nghe `127.0.0.1:5200`. Ba query cua client cho ba ket qua: hai field, ca nam field, va loi `price` (HTTP 400). Cac request mau khac nam trong `requests.http`.

## Thiet ke

- Schema SDL tham chieu: `Book { id: ID!, title: String!, author: String!, year: Int, genre: String }`; `Query { books: [Book!]! }`.
- Record C# la cai dat; du lieu co 5 sach trong bo nho.
- `POST /graphql` nhan `{ "query": "..." }`; endpoint goc `/` gioi thieu dich vu.
- Parser tim `books { ... }`, bo truong trung, tu choi truong khong ho tro theo so sanh phan biet hoa thuong.
- Resolver `ShapeBook` chi dua cac khoa duoc yeu cau vao JSON.
- Loi query rong, sai dang, hoac truong la tra 400 va `errors`; thanh cong tra 200 va `data`.

## Bang pha thu

| Thao tac | Du doan truoc khi chay | Ket qua theo hanh vi code (can chay doi chieu) | Giai thich |
|---|---|---|---|
| `books { Title }` | HTTP 400, loi truong | HTTP 400, `Truong khong ho tro: Title.` | Ten truong phan biet hoa thuong. |
| `{ book(id: 3) { title } }` | HTTP 400, sai dang | HTTP 400, `Truy van can co dang...` | Parser demo chua ho tro root `book` hoac argument. |
| `{ "query": "" }` | HTTP 400 | HTTP 400, `Truy van GraphQL khong duoc rong.` | Query rong bi chan truoc khi phan tich. |
| `GET /graphql` | HTTP 405 | HTTP 405 | Chi co route POST. |
| Bo `Content-Type` | HTTP 415 | HTTP 415 | ASP.NET model binding can JSON request. |
| Dung `price` | HTTP 400 | HTTP 400, loi truong `price` | `price` khong nam trong schema thu gon. |

Moi dong tren la ket qua du doan tu code, chua phai log chay tu may nay. Hay chay it nhat 4 ca trong `requests.http`, roi ghi lai phan hoi thuc te truoc khi nop.

## PI 4.2 - ba truy van cho BookGraphql mo rong

Ba query sau viet theo SDL mo rong cua de bai (`books(genre:)`, `book(id:)`, `addBook`). Phien ban server demo hien tai chua cai dat argument/variable/mutation; day la phan thiet ke truy van theo yeu cau PI 4.2.

### A. Ke sach Web - chi lay ten sach

```graphql
query {
  books(genre: "Web") {
    title
  }
}
```

### B. Chi tiet sach - dung variable

```graphql
query ChiTiet($id: ID!) {
  book(id: $id) {
    title
    author
    year
  }
}
```

Variables: `{ "id": "3" }`

### C. Nut them sach - mutation

```graphql
mutation {
  addBook(title: "Clean Architecture", author: "Robert C. Martin") {
    id
    title
  }
}
```
