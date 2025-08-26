// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMaintenanceInfoPacket : IMessage<GCMaintenanceInfoPacket>
    {
        private static readonly MessageParser<GCMaintenanceInfoPacket> _parser = new MessageParser<GCMaintenanceInfoPacket>(() => new GCMaintenanceInfoPacket());
        
        public static MessageParser<GCMaintenanceInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMaintenanceInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint remaining_time_;
        public uint RemainingTime
        {
            get { return remaining_time_; }
            set { remaining_time_ = value; }
        }

        private uint duration_;
        public uint Duration
        {
            get { return duration_; }
            set { duration_ = value; }
        }

        private Google.Protobuf.ByteString cause_;
        public Google.Protobuf.ByteString Cause
        {
            get { return cause_; }
            set { cause_ = value; }
        }

        public GCMaintenanceInfoPacket Clone() { return new GCMaintenanceInfoPacket(this); }

        public GCMaintenanceInfoPacket(GCMaintenanceInfoPacket other) : this()
        {
            remaining_time_ = other.remaining_time_;
            duration_ = other.duration_;
            cause_ = other.cause_;
        }

        public override bool Equals(object other) { return Equals(other as GCMaintenanceInfoPacket); }
        
        public bool Equals(GCMaintenanceInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMaintenanceInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
