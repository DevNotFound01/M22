// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCItemGroundDeletePacket : IMessage<GCItemGroundDeletePacket>
    {
        private static readonly MessageParser<GCItemGroundDeletePacket> _parser = new MessageParser<GCItemGroundDeletePacket>(() => new GCItemGroundDeletePacket());
        
        public static MessageParser<GCItemGroundDeletePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCItemGroundDeletePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public GCItemGroundDeletePacket Clone() { return new GCItemGroundDeletePacket(this); }

        public GCItemGroundDeletePacket(GCItemGroundDeletePacket other) : this()
        {
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCItemGroundDeletePacket); }
        
        public bool Equals(GCItemGroundDeletePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCItemGroundDeletePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
