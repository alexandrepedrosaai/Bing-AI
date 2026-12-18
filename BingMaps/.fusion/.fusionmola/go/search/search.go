package search
import("context";"errors";"strings")
type Page struct {Name string `json:"name"`; URL string `json:"url"`; Source string `json:"source"`}
type Provider interface {Search(context.Context,string,int)([]Page,error)}
type MockProvider struct{}
func (MockProvider) Search(ctx context.Context,q string,count int)([]Page,error){
 if err:=ctx.Err();err!=nil{return nil,err}
 if strings.TrimSpace(q)=="" || count<1 || count>20{return nil,errors.New("query or count invalid")}
 all:=[]Page{{"MOLA mission overview","https://science.nasa.gov/mission/mars-global-surveyor/","mock"},{"Azure AI Search","https://learn.microsoft.com/azure/search/","mock"}}
 if count<len(all){all=all[:count]};return all,nil
}
