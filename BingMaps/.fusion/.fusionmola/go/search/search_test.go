package search
import("context";"testing")
func TestMock(t *testing.T){r,e:=(MockProvider{}).Search(context.Background(),"MOLA",1);if e!=nil||len(r)!=1||r[0].Source!="mock"{t.Fatal(r,e)}}
func TestBadQuery(t *testing.T){_,e:=(MockProvider{}).Search(context.Background(),"",1);if e==nil{t.Fatal("expected error")}}
