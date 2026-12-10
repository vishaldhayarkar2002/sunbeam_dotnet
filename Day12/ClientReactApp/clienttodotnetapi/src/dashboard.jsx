import axios from "axios";
import { useEffect, useState } from "react";
import '../node_modules/bootstrap/dist/css/bootstrap.css';
function Dashboard() 
{
    const [emps, setEmps] =  useState([]);
    const [emp, setEmp] = useState({No : 0, Name : "", Address: ""})

    var url = `http://localhost:5055/api/emps`;

    const getEmps  = ()=>{
        axios.get(url).then((result)=>{
            setEmps(result.data);
        })
    }
    useEffect(()=>{getEmps()}, [])

    const OnTextChange =(args)=>{
        const copyOfEmp = {...emp};
        copyOfEmp[args.target.name] = args.target.value;
        setEmp(copyOfEmp);
    }

    const AddRecord = ()=>{
        axios.post(url, emp).then((result)=>{
            if(result.status == 200)
            {
                setEmp({No: 0 , Name : "", Address: ""})
                getEmps();
            }
        })
    }

    const UpdateRecord = ()=>{
        axios.put(url + "/" + emp.No, emp).then((result)=>{
            if(result.status == 200)
            {
                setEmp({No: 0 , Name : "", Address: ""})
                getEmps();
            }
        })
    }

     const RemoveRecord = (no)=>{
        axios.delete(url + "/" + no).then((result)=>{
            if(result.status == 200)
            {
                getEmps();
            }
        })
    }

    return (<>
              <div className="container" style={{margin:50}}>
                <div className="table-responsive">
                    <table className="table table-bordered">
                        <tbody>
                            <tr>
                                <td>Name</td>
                                <input type="text"
                                       name="Name"  
                                       value={emp.Name} onChange={OnTextChange}/>
                            </tr>

                             <tr>
                                <td>Address</td>
                                <input type="text"
                                       name="Address"
                                       value={emp.Address} onChange={OnTextChange}/>
                            </tr>
                            <tr>
                                <td colSpan={2}>
                                    <button className="btn btn-primary" onClick={AddRecord}>
                                        Add Record
                                    </button> { " | "}
                                    <button className="btn btn-success" onClick={UpdateRecord}>
                                        Update Record
                                    </button>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
                <hr></hr>

                    <div className="table-responsive text-center">
                      <table className="table table-bordered">
                    <thead>
                        <tr>
                            <th>No</th><th>Name</th><th>Address</th>
                        </tr>
                    </thead>

                    <tbody>
                        {
                            emps.map(e=>{
                                return <tr key={e.No}>
                                            <td>{e.No}</td>
                                            <td>{e.Name}</td>
                                            <td>{e.Address}</td>
                                            <td>
                                                <button onClick={()=>{
                                                        debugger;
                                                    setEmp(e);
                                                }} className="btn btn-warning">Edit</button>
                                            </td>

                                            <td>
                                                <button onClick={()=>{
                                                    RemoveRecord(e.No);
                                                }} className="btn btn-danger">Delete</button>
                                            </td>
                                        </tr>
                            })
                        }
                    </tbody>
                </table>
                    </div>  
              </div>
            </>);
}
export default Dashboard;
