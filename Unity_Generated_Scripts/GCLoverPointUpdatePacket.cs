// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCLoverPointUpdatePacket : IMessage<GCLoverPointUpdatePacket>
    {
        private static readonly MessageParser<GCLoverPointUpdatePacket> _parser = new MessageParser<GCLoverPointUpdatePacket>(() => new GCLoverPointUpdatePacket());
        
        public static MessageParser<GCLoverPointUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCLoverPointUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint love_point_;
        public uint LovePoint
        {
            get { return love_point_; }
            set { love_point_ = value; }
        }

        public GCLoverPointUpdatePacket Clone() { return new GCLoverPointUpdatePacket(this); }

        public GCLoverPointUpdatePacket(GCLoverPointUpdatePacket other) : this()
        {
            love_point_ = other.love_point_;
        }

        public override bool Equals(object other) { return Equals(other as GCLoverPointUpdatePacket); }
        
        public bool Equals(GCLoverPointUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCLoverPointUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
