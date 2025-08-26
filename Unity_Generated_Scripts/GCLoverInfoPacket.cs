// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCLoverInfoPacket : IMessage<GCLoverInfoPacket>
    {
        private static readonly MessageParser<GCLoverInfoPacket> _parser = new MessageParser<GCLoverInfoPacket>(() => new GCLoverInfoPacket());
        
        public static MessageParser<GCLoverInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCLoverInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint love_point_;
        public uint LovePoint
        {
            get { return love_point_; }
            set { love_point_ = value; }
        }

        public GCLoverInfoPacket Clone() { return new GCLoverInfoPacket(this); }

        public GCLoverInfoPacket(GCLoverInfoPacket other) : this()
        {
            name_ = other.name_;
            love_point_ = other.love_point_;
        }

        public override bool Equals(object other) { return Equals(other as GCLoverInfoPacket); }
        
        public bool Equals(GCLoverInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCLoverInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
