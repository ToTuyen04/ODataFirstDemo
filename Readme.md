
<div align="center">
	<h1 style="color:#2d7dd2;">OData trong ASP.NET Core Web API</h1>
	<img src="https://upload.wikimedia.org/wikipedia/commons/8/87/OData-logo.png" alt="OData logo" width="120"/>
</div>

---

<details>
<summary><strong>Giới thiệu OData</strong></summary>

<blockquote>
<b>OData (Open Data Protocol)</b> là một giao thức chuẩn dựa trên HTTP, cho phép truy vấn và thao tác dữ liệu theo cách nhất quán, linh hoạt. OData hỗ trợ các thao tác như <mark>lọc</mark>, <mark>phân trang</mark>, <mark>sắp xếp</mark>, <mark>chọn trường dữ liệu</mark>... trực tiếp qua URL, giúp xây dựng API mạnh mẽ, dễ mở rộng và tích hợp.
</blockquote>

<ul>
<li><b>Ứng dụng:</b>
	<ul>
		<li>Xây dựng các API cho hệ thống quản lý dữ liệu lớn, hệ thống báo cáo, dashboard, các ứng dụng cần truy vấn động.</li>
		<li>Dễ dàng tích hợp với các công cụ BI, Excel, Power BI, SAP...</li>
	</ul>
</li>
</ul>

<details>
<summary><strong>So sánh OData với REST, gRPC, GraphQL</strong></summary>

<table>
	<thead>
		<tr>
			<th>Tiêu chí</th>
			<th>OData</th>
			<th>RESTful API</th>
			<th>gRPC</th>
			<th>GraphQL</th>
		</tr>
	</thead>
	<tbody>
		<tr>
			<td>Chuẩn hóa truy vấn</td>
			<td><b>Có</b> (lọc, phân trang, chọn trường, sắp xếp qua URL)</td>
			<td>Không chuẩn hóa, mỗi API tự định nghĩa</td>
			<td>Không, định nghĩa qua proto</td>
			<td><b>Có</b> (truy vấn động, chọn trường, filter)</td>
		</tr>
		<tr>
			<td>Giao thức</td>
			<td>HTTP</td>
			<td>HTTP</td>
			<td>HTTP/2, TCP</td>
			<td>HTTP</td>
		</tr>
		<tr>
			<td>Định dạng dữ liệu</td>
			<td>JSON, XML, Atom</td>
			<td>JSON, XML</td>
			<td>Protobuf (nhanh, nhỏ gọn)</td>
			<td>JSON</td>
		</tr>
		<tr>
			<td>Tính động</td>
			<td><b>Cao</b> (truy vấn động qua URL)</td>
			<td>Thấp (mỗi endpoint cố định)</td>
			<td>Thấp (mỗi RPC cố định)</td>
			<td><b>Rất cao</b> (client tự định nghĩa truy vấn)</td>
		</tr>
		<tr>
			<td>Hỗ trợ metadata</td>
			<td><b>Có</b> (tự sinh $metadata)</td>
			<td>Không</td>
			<td>Không</td>
			<td>Không</td>
		</tr>
		<tr>
			<td>Học & triển khai</td>
			<td>Trung bình</td>
			<td>Dễ</td>
			<td>Khó (cần proto, codegen)</td>
			<td>Trung bình</td>
		</tr>
		<tr>
			<td>Ứng dụng phù hợp</td>
			<td>Hệ thống quản trị, báo cáo, tích hợp BI</td>
			<td>Web API phổ thông</td>
			<td>Microservices, hiệu năng cao</td>
			<td>API phức tạp, mobile, frontend cần chủ động dữ liệu</td>
		</tr>
	</tbody>
</table>

</details>
</details>

---

# Hướng dẫn sử dụng OData trong project ODataProduct

>Dự án này minh họa cách áp dụng OData vào ASP.NET Core Web API với các thao tác cơ bản: Select, Filter, OrderBy, Top, Skip, Count.


## 1. <span style="color:#2d7dd2;">Cấu hình OData</span>

<ol>
<li><b>Tạo extension cấu hình OData</b> trong <code>Extensions/ServiceCollectionExtensions.cs</code>:</li>
</ol>

```csharp
public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddODataConfiguration(this IServiceCollection services)
	{
		services.AddControllers().AddOData(option => option
			.Select().Filter().Count().OrderBy()
			.Expand().SetMaxTop(100)
			.AddRouteComponents("odata", GetEdmModel()));
		return services;
	}
	private static IEdmModel GetEdmModel()
	{
		ODataConventionModelBuilder modelBuilder = new ODataConventionModelBuilder();
		modelBuilder.EntitySet<Gadgets>("GadgetsOdata");
		return modelBuilder.GetEdmModel();
	}
}
```

<ol start="2">
<li><b>Đăng ký extension</b> trong <code>Program.cs</code>:</li>
</ol>

```csharp
// builder.Services.AddControllers().AddOData(option => option.Select().Filter().Count().OrderBy().Expand().SetMaxTop(100));
// Thay dòng trên bằng:
builder.Services.AddODataConfiguration();
```

---

## 2. <span style="color:#2d7dd2;">Các ví dụ sử dụng OData</span>

<details>
<summary><b>Chọn trường dữ liệu (<code>$select</code>)</b></summary>

```http
GET https://localhost:7134/gadget/Get?$select=ProductName,Cost
```
<details>
<summary>Kết quả</summary>

```json
[
	{
		"ProductName": "Samsung Galaxy",
		"Cost": 12000.00
	},
	{
		"ProductName": "iphone",
		"Cost": 13000.00
	}
]
```
</details>
</details>

<details>
<summary><b>Lọc dữ liệu (<code>$filter</code>)</b></summary>

```http
GET https://localhost:7134/gadget/Get?$filter=ProductName eq 'Samsung Galaxy'
```
<details>
<summary>Kết quả</summary>

```json
[
	{
		"id": 3,
		"productName": "Samsung Galaxy",
		"brand": "Samsung",
		"cost": 12000.00,
		"type": "Mobile"
	}
]
```
</details>
</details>

<details>
<summary><b>Sắp xếp (<code>$orderby</code>)</b></summary>

```http
GET https://localhost:7134/gadget/Get?$orderby=id desc
```
</details>

<details>
<summary><b>Giới hạn số lượng bản ghi (<code>$top</code>)</b></summary>

<blockquote>Cần cấu hình <code>SetMaxTop()</code> trong OData option.</blockquote>

```http
GET https://localhost:7134/gadget/Get?$top=2
```
</details>

<details>
<summary><b>Bỏ qua bản ghi đầu (<code>$skip</code>)</b></summary>

```http
GET https://localhost:7134/gadget/Get?$skip=1
```
</details>

<details>
<summary><b>Đếm số lượng bản ghi (<code>$count</code>)</b></summary>

<blockquote>Cần cấu hình <code>.Count()</code> trong OData option và sử dụng route <code>/odata/GadgetsOdata</code>.</blockquote>

```http
GET https://localhost:7134/odata/GadgetsOdata?$count=true
```
<details>
<summary>Kết quả</summary>

```json
{
	"@odata.context": "https://localhost:7134/odata/$metadata#GadgetsOdata",
	"@odata.count": 2,
	"value": [
		{
			"Id": 3,
			"ProductName": "Samsung Galaxy",
			"Brand": "Samsung",
			"Cost": 12000.00,
			"Type": "Mobile"
		},
		{
			"Id": 4,
			"ProductName": "iphone",
			"Brand": "Apple",
			"Cost": 13000.00,
			"Type": "Mobile"
		}
	]
}
```
</details>
</details>

---

## 3. <span style="color:#2d7dd2;">Lưu ý</span>

<ul>
<li>Đảm bảo đã cài đặt các package: <code>Microsoft.AspNetCore.OData</code>, <code>Microsoft.EntityFrameworkCore</code>, ...</li>
<li>Đường dẫn OData chuẩn: <code>/odata/GadgetsOdata</code></li>
<li>Có thể kết hợp nhiều query option cùng lúc: <code>$select</code>, <code>$filter</code>, <code>$orderby</code>, <code>$top</code>, <code>$skip</code>, <code>$count</code>.</li>
</ul>

<hr/>
<div align="center"><i>Tài liệu này hướng dẫn nhanh cách áp dụng OData cho project ASP.NET Core Web API.</i></div>
