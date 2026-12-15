/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 29.11.2026
 * Time: 09:24
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace NmeaLogViewer {
    partial class MainForm {
        
        public static long CountLinesInFile(string filePath) {
            if ( filePath.Length == 0 ) { return 0; }
            byte[]  buffer          = new byte[4096];
            long    cntrLines       = 0;
            int     cntrReadBytes;

            using (FileStream fs = File.OpenRead(filePath)) {
                while ((cntrReadBytes = fs.Read(buffer, 0, buffer.Length)) > 0) {
                    for (int i = 0; i < cntrReadBytes; i++) {
                        if (buffer[i] == 10) {
                            cntrLines++;
                        }
                    }
                }
            }
            return cntrLines + 1;
        }
        
         private static Dictionary<string, int> countUniqueNme(ref List<NmeaLine> lines) {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            int count = 0;
            foreach ( NmeaLine nmeaLine in lines ) {
                if ( counts.TryGetValue( nmeaLine.NmeId, out count ) ) {
                    counts[nmeaLine.NmeId] = count + 1;
                } else {
                    counts.Add(nmeaLine.NmeId, 1 );
                }
            }
            return counts;
        }
        
        public static void FillTreeViewWithRegexes( ref TreeView trvw, ref List<RegexOption> rgxs ) {
            trvw.Nodes.Clear();
            
            foreach ( RegexOption rgx in rgxs ) {
                TreeNode node = new TreeNode( rgx.NmeName );
                string[] grNames = rgx.rx.GetGroupNames();
                node.Tag = rgx.LineIds;
                for ( int idx = 1; idx < grNames.Length; idx++ ) {
                    TreeNode nodeI = node.Nodes.Add( grNames[idx] );
                    try {
                        List<double> dataY = rgx.Values[idx - 1];
                        nodeI.Text = grNames[idx] + " [" + dataY.Count + "]";
                        DictionaryLite dict = rgx.Dictionary[idx - 1];
                        NodeSeries nodeSer = new NodeSeries( ref rgx.LineIds, ref dataY, ref dict );
                        nodeI.Tag = nodeSer;
                    } catch {}
                }
                trvw.Nodes.Add( node );
                node.Expand();
            }
        }
        
        
        public static string TimeSpanToHHMMSSmmm( TimeSpan timeSpan ) {
            return string.Format("{0:00}:{1:00}:{2:00}.{3:000}",
                    (int)timeSpan.TotalHours,
                    timeSpan.Minutes,
                    timeSpan.Seconds,
                    timeSpan.Milliseconds);
        }
        
        
    }
}
