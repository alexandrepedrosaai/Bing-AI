package search
import("context";"testing")
func TestMock(t *testing.T){r,e:=(Mock{}).Query(context.Background(),"Mars");if e!=nil||len(r)!=1||r[0].Source!="mock"{t.Fatal(r,e)}}
func TestProxyRequiresHTTPS(t *testing.T){_,e:=(Proxy{Endpoint:"http://localhost:44"}).Query(context.Background(),"Mars");if e==nil{t.Fatal("should reject insecure proxy")}}
