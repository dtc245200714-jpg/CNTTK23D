# Bai4 - EduSubmit REST va GraphQL

> Thay `MSSV` va `Ho ten` trong tieu de PR truoc khi nop.

Project minh hoa REST va mot diem cuoi GraphQL cho danh sach bai tap. GraphQL cho phep tung man hinh chon cac truong can thiet; REST van duoc giu lai cho tai nguyen co hinh dang co dinh.

## Yeu cau

- .NET 10 SDK
- Terminal va VS Code (tuy chon: REST Client de chay `requests.http`)

## Chay

Mo terminal tai thu muc `Bai4`, sau do chay:

```powershell
dotnet build
dotnet run --project src/Submission.GraphqlApi
```

API lang nghe `http://127.0.0.1:5000`. Mo terminal thu hai:

```powershell
dotnet run --project src/Submission.GraphqlClient
```

Client in hai phan hoi GraphQL hop le, mot loi truong khong ho tro va so byte REST/GraphQL. Endpoint REST `/api/assignments` tra du cac truong, con client GraphQL gui truy van rut gon.

## Thiet ke

1. **Truong cho tung man hinh:** danh sach sinh vien can `id`, `title`, `isOpen`; bang dieu khien giang vien can `id`, `title`, `dueDate`, `submissionCount`, `maxPoints`.
2. **Kieu va quan he:** `Assignment` co id, title, description, dueDate, isOpen, maxPoints va danh sach `Submission`; moi Submission co studentCode va status.
3. **Diem vao:** `POST /graphql`, truy van goc `assignments`.
4. **Resolver:** `SimpleGraphqlExecutor` tao dictionary chi gom truong duoc hoi; `dueDate` co dinh dang `yyyy-MM-dd`, `submissionCount` dem submission, `maxPoints` doc tu bai tap.
5. **Loi:** query rong, sai hinh dang hoac co truong khong ho tro tra HTTP 400 cung `errors`; query hop le tra HTTP 200 cung `data`.

### Vi sao dung Dictionary va JsonElement?

API dung `Dictionary<string, object?>` de tao JSON co dung cac khoa ma man hinh yeu cau. Neu dung DTO co dinh, cac truong khong can van xuat hien, lam mat y nghia chon truong. Client doc JSON bang `JsonDocument`/`JsonElement` vi cau truc ket qua thay doi theo query; khong can tao DTO rieng cho tung hinh dang.

## REST hay GraphQL cho EduSubmit?

Dung ca hai. REST hop voi thao tac co tai nguyen va hinh dang on dinh, de dung cache HTTP. GraphQL phu hop man hinh tong hop du lieu voi bo truong khac nhau. Khi mo rong that, can kiem soat do sau/chi phi truy van va toi uu resolver (vi du DataLoader). Ban demo dung parser don gian de hoc co che, khong phai GraphQL server day du.

## Bang pha thu

| Thao tac | Du doan | Ket qua mong doi | Giai thich |
|---|---|---|---|
| `assignments { id title score }` | 400, loi `score` | 400, `Truong khong ho tro: score.` | Chi chap nhan field trong schema rut gon. |
| Query rong | 400, co `errors` | 400, `Truy van GraphQL khong duoc rong.` | Khong co query de phan tich. |
| `assignments { Title }` | 400 do sai hoa thuong | 400, `Truong khong ho tro: Title.` | Ten field phan biet hoa thuong. |
| `assignments { id id title }` | 200; id mot lan | 200; field trung duoc loai bo | `Distinct` loai field lap. |
| `query { banana { id } assignments { id } }` | 200; parser tim nhanh `assignments` | 200; chi co `assignments` trong data | Parser regex bo qua root field khong nhan dien. |
| `assignments { title submissions { status } }` | 400 | 400, sai dang query | Parser demo khong xu ly selection long. |
| `assignment(id: 1) { title }` | 400 | 400, sai dang query | Ban demo chua ho tro root field/argument nay. |
| JSON dung key `q` thay vi `query` | 400 | 400, query rong | Model binding khong tim thay `Query`. |
| `GET /graphql` | 405 | 405 | Chi dang ky POST cho GraphQL. |
| POST JSON nhung bo `Content-Type` | 415 | 415 | Model binding chi doc JSON khi co media type phu hop. |

Bang ghi ket qua du doan theo hanh vi code, chua phai log chay tu may nay. Chay it nhat bon ca trong `requests.http` de ghi lai ket qua thuc te. So byte phan hoi duoc do theo UTF-8; ket qua thay doi neu sua du lieu mau.

## Git va PR

Trong fork repo lop, dat thu muc nay vao vi tri `Bai4` cua ban, commit cac buoc lam viec voi thong diep ro rang, push nhanh len fork, roi tao PR vao repo lop voi tieu de:

```text
Bai4 - MSSV - Ho ten
```

Chi thay doi thu muc bai cua ban; khong commit `bin/` hoac `obj/`. Han nop theo thong bao cua lop.
