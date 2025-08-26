// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDRecvShutdownPacket : IMessage<GDRecvShutdownPacket>
    {
        private static readonly MessageParser<GDRecvShutdownPacket> _parser = new MessageParser<GDRecvShutdownPacket>(() => new GDRecvShutdownPacket());
        
        public static MessageParser<GDRecvShutdownPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDRecvShutdownPacket() { OnConstruction(); }

        partial void OnConstruction();

        private int start_sec_;
        public int StartSec
        {
            get { return start_sec_; }
            set { start_sec_ = value; }
        }

        private bool maintenance_;
        public bool Maintenance
        {
            get { return maintenance_; }
            set { maintenance_ = value; }
        }

        private int maintenance_duration_;
        public int MaintenanceDuration
        {
            get { return maintenance_duration_; }
            set { maintenance_duration_ = value; }
        }

        public GDRecvShutdownPacket Clone() { return new GDRecvShutdownPacket(this); }

        public GDRecvShutdownPacket(GDRecvShutdownPacket other) : this()
        {
            start_sec_ = other.start_sec_;
            maintenance_ = other.maintenance_;
            maintenance_duration_ = other.maintenance_duration_;
        }

        public override bool Equals(object other) { return Equals(other as GDRecvShutdownPacket); }
        
        public bool Equals(GDRecvShutdownPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDRecvShutdownPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
