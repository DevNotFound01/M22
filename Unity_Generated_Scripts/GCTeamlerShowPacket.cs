// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCTeamlerShowPacket : IMessage<GCTeamlerShowPacket>
    {
        private static readonly MessageParser<GCTeamlerShowPacket> _parser = new MessageParser<GCTeamlerShowPacket>(() => new GCTeamlerShowPacket());
        
        public static MessageParser<GCTeamlerShowPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCTeamlerShowPacket() { OnConstruction(); }

        partial void OnConstruction();

        private bool is_show_;
        public bool IsShow
        {
            get { return is_show_; }
            set { is_show_ = value; }
        }

        public GCTeamlerShowPacket Clone() { return new GCTeamlerShowPacket(this); }

        public GCTeamlerShowPacket(GCTeamlerShowPacket other) : this()
        {
            is_show_ = other.is_show_;
        }

        public override bool Equals(object other) { return Equals(other as GCTeamlerShowPacket); }
        
        public bool Equals(GCTeamlerShowPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCTeamlerShowPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
