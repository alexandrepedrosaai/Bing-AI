package search
import("context";"encoding/json";"errors";"fmt";"net/http";"net/url";"strings";"time")
type Result struct{Title string `json:"title"`; URL string `json:"url"`; Source string `json:"source"`}
type Provider interface{Query(context.Context,string)([]Result,error)}
type Mock struct{}
func(Mock)Query(_ context.Context,q string)([]Result,error){q=strings.TrimSpace(q);if q==""{return nil,errors.New("empty query")};return []Result{{Title:"Mock research context: "+q,URL:"https://example.org/mock",Source:"mock"}},nil}
// Adapter calls a trusted, explicitly configured agent proxy under an allowlisted URL.
// The retired direct Bing Search v7 API is deliberately not called.
type Proxy struct{ Endpoint string; Client *http.Client }
func(p Proxy)Query(ctx context.Context,q string)([]Result,error){u,e:=url.Parse(p.Endpoint);if e!=nil||u.Scheme!="https"||u.Host==""||u.User!=nil{return nil,errors.New("proxy URL must be HTTPS")};v:=u.Query();v.Set("q",q);u.RawQuery=v.Encode();req,e:=http.NewRequestWithContext(ctx,http.MethodGet,u.String(),nil);if e!=nil{return nil,e};client:=p.Client;if client==nil{client=&http.Client{Timeout:10*time.Second}};res,e:=client.Do(req);if e!=nil{return nil,e};defer res.Body.Close();if res.StatusCode!=200{return nil,fmt.Errorf("proxy returned %d",res.StatusCode)};var out []Result;if e:=json.NewDecoder(http.MaxBytesReader(nil,res.Body,1<<20)).Decode(&out);e!=nil{return nil,e};return out,nil}
