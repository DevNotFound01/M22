// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGLogoutPacket : IMessage<GGLogoutPacket>
    {
        private static readonly MessageParser<GGLogoutPacket> _parser = new MessageParser<GGLogoutPacket>(() => new GGLogoutPacket());
        
        public static MessageParser<GGLogoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGLogoutPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GGLogoutPacket Clone() { return new GGLogoutPacket(this); }

        public GGLogoutPacket(GGLogoutPacket other) : this()
        {
            name_ = other.name_;
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GGLogoutPacket); }
        
        public bool Equals(GGLogoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGLogoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
