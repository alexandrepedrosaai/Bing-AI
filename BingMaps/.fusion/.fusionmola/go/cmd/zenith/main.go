package main
import("context";"encoding/json";"flag";"fmt";"log";"os";"example.com/zenithfusion/search";"example.com/zenithfusion/mola")
func main(){
 mode:=flag.String("mode","search","search or mola"); query:=flag.String("query","Mars topography","query"); raster:=flag.String("raster","","image path"); meta:=flag.String("meta","","metadata json file"); row:=flag.Int("row",0,"raster row");col:=flag.Int("col",0,"raster column");flag.Parse()
 switch *mode{
 case "search": pages,e:=(search.MockProvider{}).Search(context.Background(),*query,5);if e!=nil{log.Fatal(e)};out,_:=json.MarshalIndent(pages,"","  ");fmt.Println(string(out))
 case "mola":if *raster==""||*meta==""{log.Fatal("-raster and -meta required")};b,e:=os.ReadFile(*meta);if e!=nil{log.Fatal(e)};var m mola.Metadata;if e=json.Unmarshal(b,&m);e!=nil{log.Fatal(e)}
 reader,e:=mola.Open(*raster,m);if e!=nil{log.Fatal(e)};defer reader.Close();value,valid,e:=reader.Elevation(*row,*col);if e!=nil{log.Fatal(e)};fmt.Printf("elevation=%g valid=%t product=%s\n",value,valid,m.ProductID)
 default: log.Fatal("unknown mode")
 }
}
